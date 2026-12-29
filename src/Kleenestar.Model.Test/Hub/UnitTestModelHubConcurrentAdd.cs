using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;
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
