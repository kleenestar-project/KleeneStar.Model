using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;

namespace Kleenestar.Model.Test.Hub
{
    /// <summary>
    /// Tests the conditional write of a password hash on a real SQLite file, where it is one
    /// UPDATE statement: it replaces only the hash a password was checked against, so two
    /// changes confirmed with the same password cannot both succeed.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestModelHubPasswordHash : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "kleenestar-password-" + Guid.NewGuid().ToString("N"));
        private readonly DatabaseSettings _previous = ModelHub.DatabaseSettings;
        private readonly Guid _identityId = Guid.NewGuid();

        /// <summary>
        /// Creates a database file holding one identity with the hash "old".
        /// </summary>
        public UnitTestModelHubPasswordHash()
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
            db.Identities.Add(new Identity
            {
                Id = _identityId,
                Name = "alice",
                UserName = "alice",
                Email = "alice@kleenestar.test",
                PasswordHash = "old",
                PasswordChangeRequired = true
            });
            db.SaveChanges();
        }

        /// <summary>
        /// Restores the settings and removes the database file.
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
        /// Tests that the expected hash is replaced, with the time and the mark, and that the
        /// version of the identities moves, since the bulk statement passes the interceptors.
        /// </summary>
        [Fact]
        public void ExpectedHashIsReplaced()
        {
            // arrange
            var version = EntityVersions.Of(typeof(Identity));
            var changed = new DateTime(2026, 12, 12, 20, 0, 0, DateTimeKind.Utc);

            // act
            var replaced = ModelHub.ReplacePasswordHash(_identityId, "old", "new", changed, changeRequired: false);

            // validation
            Assert.True(replaced);
            Assert.Equal("new", ModelHub.GetPasswordHash(_identityId));
            Assert.NotEqual(version, EntityVersions.Of(typeof(Identity)));

            using var db = ModelHub.CreateDbContext();
            var identity = db.Identities.AsNoTracking().Single(x => x.Id == _identityId);
            Assert.Equal(changed, identity.PasswordChanged);
            Assert.False(identity.PasswordChangeRequired);
        }

        /// <summary>
        /// Tests that a hash other than the expected one is left alone, and so is the mark.
        /// </summary>
        [Fact]
        public void OtherHashIsLeftAlone()
        {
            // act
            var replaced = ModelHub.ReplacePasswordHash(_identityId, "stale", "new", DateTime.UtcNow, changeRequired: false);

            // validation
            Assert.False(replaced);
            Assert.Equal("old", ModelHub.GetPasswordHash(_identityId));

            using var db = ModelHub.CreateDbContext();
            Assert.True(db.Identities.AsNoTracking().Single(x => x.Id == _identityId).PasswordChangeRequired);
        }

        /// <summary>
        /// Tests that without a mark given the stored one is kept.
        /// </summary>
        [Fact]
        public void MarkIsKeptWhenNotGiven()
        {
            // act
            Assert.True(ModelHub.ReplacePasswordHash(_identityId, "old", "rehashed", DateTime.UtcNow));

            // validation
            using var db = ModelHub.CreateDbContext();
            Assert.True(db.Identities.AsNoTracking().Single(x => x.Id == _identityId).PasswordChangeRequired);
        }

        /// <summary>
        /// Tests that an identity that does not exist is not written.
        /// </summary>
        [Fact]
        public void UnknownIdentityIsNotWritten()
        {
            Assert.False(ModelHub.ReplacePasswordHash(Guid.NewGuid(), "old", "new", DateTime.UtcNow));
            Assert.Null(ModelHub.GetPasswordHash(Guid.NewGuid()));
        }

        /// <summary>
        /// Tests that of several changes confirmed against the same hash at once exactly one
        /// succeeds, and its hash is the one stored.
        /// </summary>
        [Fact]
        public async Task ParallelChangesOverTheSameHashHaveOneWinner()
        {
            // arrange
            using var start = new ManualResetEventSlim(false);
            var tasks = Enumerable.Range(0, 8)
                .Select(i => Task.Run(() =>
                {
                    start.Wait();

                    return ModelHub.ReplacePasswordHash(_identityId, "old", "new-" + i, DateTime.UtcNow, changeRequired: false) ? "new-" + i : null;
                }, TestContext.Current.CancellationToken))
                .ToArray();

            // act
            start.Set();
            var results = await Task.WhenAll(tasks).WaitAsync(TimeSpan.FromSeconds(60), TestContext.Current.CancellationToken);

            // validation
            var winners = results.Where(x => x is not null).ToList();
            Assert.Single(winners);
            Assert.Equal(winners[0], ModelHub.GetPasswordHash(_identityId));
        }
    }
}
