using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using ObjectEntity = KleeneStar.Model.Entities.Object;

namespace Kleenestar.Model.Test.Hub
{
    /// <summary>
    /// Tests that requests writing the same row for the first time at once all succeed and leave
    /// one row. It runs on a real SQLite file: the in-memory provider of the other tests knows no
    /// unique index.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestModelHubConcurrentAdd : IDisposable
    {
        private const int Rounds = 3;
        private const int Writers = 4;

        private readonly string _directory = Path.Combine(Path.GetTempPath(), "kleenestar-concurrent-" + Guid.NewGuid().ToString("N"));
        private readonly DatabaseSettings _previous = ModelHub.DatabaseSettings;
        private readonly Guid _ownerId = Guid.NewGuid();
        private readonly Guid _workspaceId = Guid.NewGuid();
        private readonly Guid _classId = Guid.NewGuid();

        /// <summary>
        /// Points the model hub at a fresh SQLite file with an account, a workspace and a class.
        /// </summary>
        public UnitTestModelHubConcurrentAdd()
        {
            Directory.CreateDirectory(_directory);

            ModelHub.DatabaseSettings = new DatabaseSettings
            {
                Provider = "Microsoft.Data.Sqlite",
                Assembly = "KleeneStar.Model.Sqlite",
                ConnectionString = $"Data Source={Path.Combine(_directory, "kleenestar.db")};Pooling=False"
            };

            using var db = ModelHub.CreateDbContext();

            db.Database.EnsureCreated();
            db.Identities.Add(new Identity { Id = _ownerId, Name = "Reader", Email = "reader@example.com" });
            db.Workspaces.Add(new Workspace { Id = _workspaceId, Key = "CON", Name = "Concurrency" });
            db.Classes.Add(new Class { Id = _classId, Name = "Ticket", WorkspaceId = _workspaceId });
            db.SaveChanges();
        }

        /// <summary>
        /// Restores the settings and removes the files.
        /// </summary>
        public void Dispose()
        {
            ModelHub.DatabaseSettings = _previous;

            try
            {
                Directory.Delete(_directory, recursive: true);
            }
            catch (IOException)
            {
                // a file still held by the sqlite runtime is left to the temp folder's cleanup
            }

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Tests that an object opened for the first time by several requests at once is recorded
        /// once, and that a like given in the same moment is kept.
        /// </summary>
        [Fact]
        public void FirstVisit()
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var objectId = AddObject(round);

                // act
                AtOnce(x => ModelHub.UpsertObjectVisit(_ownerId, objectId, null, x != 0, x == 0 ? true : null));

                // validation
                using var db = ModelHub.CreateDbContext();
                var visit = Assert.Single(db.ObjectVisits.AsNoTracking().Where(x => x.ObjectId == objectId));
                Assert.True(visit.Liked);
                Assert.NotEqual(default, visit.LastVisited);
            }
        }

        /// <summary>
        /// Tests that the first saves of a draft arriving at once leave one draft.
        /// </summary>
        [Fact]
        public void FirstDraft()
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var objectId = AddObject(round);

                // act
                AtOnce(x => ModelHub.UpsertObjectDraft(objectId, $"Summary {x}", null, _ownerId));

                // validation
                using var db = ModelHub.CreateDbContext();
                Assert.Single(db.ObjectDrafts.AsNoTracking().Where(x => x.ObjectId == objectId));
            }
        }

        /// <summary>
        /// Tests that a setting of an account stored for the first time by several requests at once
        /// is stored once, and that removing it at once does not fail either.
        /// </summary>
        [Fact]
        public void FirstSetting()
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var key = $"key-{round}";

                // act
                AtOnce(x => ModelHub.SetUserSessionValue(_ownerId, "test", key, $"value {x}"));

                // validation
                using var db = ModelHub.CreateDbContext();
                Assert.Single(db.UserSessions.AsNoTracking().Where(x => x.Key == key));

                AtOnce(_ => ModelHub.SetUserSessionValue(_ownerId, "test", key, null));
                Assert.Empty(db.UserSessions.AsNoTracking().Where(x => x.Key == key));
            }
        }

        /// <summary>
        /// Tests that the first requests of a sign-in arriving at once record one session.
        /// </summary>
        [Fact]
        public void FirstRequestOfASignIn()
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var grantId = $"grant-{round}";

                // act
                AtOnce(_ => ModelHub.TouchIdentitySession(new IdentitySession
                {
                    OwnerId = _ownerId,
                    GrantId = grantId,
                    Device = "Test",
                    Created = DateTime.UtcNow,
                    LastActive = DateTime.UtcNow
                }));

                // validation
                using var db = ModelHub.CreateDbContext();
                Assert.Single(db.IdentitySessions.AsNoTracking().Where(x => x.GrantId == grantId));
            }
        }

        /// <summary>
        /// Tests that a workspace opened for the first time by several requests at once is recorded once.
        /// </summary>
        [Fact]
        public void FirstWorkspaceVisit()
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var workspace = new Workspace { Id = Guid.NewGuid(), Key = $"W{round}", Name = $"Workspace {round}" };

                using var db = ModelHub.CreateDbContext();
                db.Workspaces.Add(workspace);
                db.SaveChanges();

                // act
                AtOnce(_ => ModelHub.UpsertWorkspaceBookmark(_ownerId, workspace.Id, null, true));

                // validation
                Assert.Single(db.WorkspaceBookmarks.AsNoTracking().Where(x => x.WorkspaceId == workspace.Id));
            }
        }

        /// <summary>
        /// Tests that objects created at once in one workspace are each given a key of their own.
        /// </summary>
        [Fact]
        public void KeysReservedAtOnce()
        {
            // arrange
            var keys = new ConcurrentBag<string>();

            // act
            for (var round = 0; round < Rounds; round++)
            {
                AtOnce(_ => keys.Add(ModelHub.ReserveObjectKey("CON")));
            }

            // validation
            Assert.Equal(Rounds * Writers, keys.Distinct().Count());
            Assert.All(keys, x => Assert.Matches("^CON-[0-9]+$", x));
        }

        /// <summary>
        /// Tests that a key follows the highest number the workspace ever used: that of an object,
        /// of one that is gone and of one that moved away, compared as numbers and among the keys
        /// of this workspace only.
        /// </summary>
        [Fact]
        public void KeyFollowsTheHighestNumber()
        {
            // arrange
            var other = AddObject(9);
            AddObject(100);

            // act & validation
            Assert.Equal("CON-101", ModelHub.ReserveObjectKey("CON"));

            using (var db = ModelHub.CreateDbContext())
            {
                // an object that is gone, and one that moved away
                db.IssuedObjectKeys.Add(new IssuedObjectKey { Key = "CON-200" });
                db.SaveChanges();
                Assert.Equal("CON-201", ModelHub.ReserveObjectKey("CON"));

                db.ObjectKeyAliases.Add(new ObjectKeyAlias { Key = "CON-300", ObjectId = other });
                db.SaveChanges();
                Assert.Equal("CON-301", ModelHub.ReserveObjectKey("CON"));

                // leading zeros count as their number, other workspaces and other texts not at all
                db.IssuedObjectKeys.Add(new IssuedObjectKey { Key = "CON-000302" });
                db.IssuedObjectKeys.Add(new IssuedObjectKey { Key = "CONX-900" });
                db.IssuedObjectKeys.Add(new IssuedObjectKey { Key = "CON-9OO" });
                db.SaveChanges();
            }

            Assert.Equal("CON-303", ModelHub.ReserveObjectKey("CON"));
        }

        /// <summary>
        /// Adds an object nobody has opened.
        /// </summary>
        /// <param name="number">The number in its key.</param>
        /// <returns>The id of the object.</returns>
        private Guid AddObject(int number)
        {
            var @object = new ObjectEntity(Guid.NewGuid()) { Key = $"CON-{number}", Summary = $"Object {number}", WorkspaceId = _workspaceId, ClassId = _classId };

            using var db = ModelHub.CreateDbContext();

            db.Objects.Add(@object);
            db.SaveChanges();

            return @object.Id;
        }

        /// <summary>
        /// Tests that a setting of a plugin saved for the first time by several requests at once
        /// is kept once. The index over plugin, workspace and name does not see to it for a
        /// setting of the installation: two empty workspaces are different ones to it.
        /// </summary>
        /// <param name="installation">Whether the setting belongs to the installation rather
        /// than to a workspace.</param>
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void PluginSettings(bool installation)
        {
            for (var round = 0; round < Rounds; round++)
            {
                // arrange
                var name = $"setting{round}";
                Guid? workspaceId = installation ? null : _workspaceId;

                // act
                AtOnce(x => ModelHub.SetPluginSetting("test.plugin", workspaceId, name, $"{x}", null));

                // validation
                var setting = Assert.Single(ModelHub.GetPluginSettings("test.plugin", name));
                Assert.Equal(workspaceId, setting.WorkspaceId);
                Assert.Equal(setting.Value, ModelHub.GetPluginSetting("test.plugin", workspaceId, name).Value);
            }
        }

        /// <summary>
        /// Tests on a real database which objects count as approved: those whose latest approval
        /// that was not withdrawn is approved, unless a policy that had approved was asked again.
        /// </summary>
        [Fact]
        public void ApprovedObjects()
        {
            // arrange
            var (manager, budget) = (Guid.NewGuid(), Guid.NewGuid());
            var number = 0;

            Guid Ask(params (Guid Policy, ApprovalState State)[] approvals)
            {
                var objectId = AddObject(100 + number++);
                using var db = ModelHub.CreateDbContext();

                db.Approvals.AddRange(approvals.Select((x, i) => new Approval
                {
                    Id = Guid.NewGuid(),
                    ObjectId = objectId,
                    PolicyId = x.Policy,
                    PolicyName = x.Policy == manager ? "Manager" : "Budget",
                    Steps = "[]",
                    State = x.State,
                    RequestedById = _ownerId,
                    Requested = DateTime.UtcNow.AddHours(i - 10),
                    StepStarted = DateTime.UtcNow,
                    Version = Guid.NewGuid()
                }));
                db.SaveChanges();

                return objectId;
            }

            Guid[] approved =
            [
                Ask((manager, ApprovalState.Approved)),
                Ask((manager, ApprovalState.Rejected), (manager, ApprovalState.Approved)),
                Ask((manager, ApprovalState.Approved), (budget, ApprovalState.Cancelled)),
                Ask((manager, ApprovalState.Approved), (manager, ApprovalState.Cancelled), (manager, ApprovalState.Approved))
            ];
            Guid[] others =
            [
                Ask(),
                Ask((manager, ApprovalState.Pending)),
                Ask((manager, ApprovalState.Approved), (manager, ApprovalState.Cancelled)),
                Ask((manager, ApprovalState.Approved), (budget, ApprovalState.Rejected)),
                Ask((manager, ApprovalState.Approved), (budget, ApprovalState.Approved), (manager, ApprovalState.Pending), (budget, ApprovalState.Approved)),
                Ask((budget, ApprovalState.Approved), (manager, ApprovalState.Approved), (manager, ApprovalState.Cancelled))
            ];

            // act and validation
            Assert.Equal(approved.Order(), ModelHub.GetApprovalObjectIds(ApprovalState.Approved).Order());
            Assert.All(approved, x => Assert.True(ModelHub.IsApproved(x)));
            Assert.All(others, x => Assert.False(ModelHub.IsApproved(x)));
        }

        /// <summary>
        /// Runs a write on several threads that start together, and fails when one of them does.
        /// </summary>
        /// <param name="write">The write, given the number of its thread.</param>
        private static void AtOnce(Action<int> write)
        {
            using var start = new Barrier(Writers);

            var writers = Enumerable.Range(0, Writers).Select(x => Task.Factory.StartNew
            (
                () =>
                {
                    start.SignalAndWait();
                    write(x);
                },
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            )).ToArray();

            Task.WaitAll(writers);
        }
    }
}
