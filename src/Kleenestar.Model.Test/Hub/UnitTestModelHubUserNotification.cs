using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;

namespace Kleenestar.Model.Test.Hub
{
    /// <summary>
    /// Tests notification changes across independent SQLite connections.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestModelHubUserNotification : IDisposable
    {
        private readonly DatabaseSettings _previous = ModelHub.DatabaseSettings;
        private readonly Guid _ownerId = Guid.NewGuid();
        private readonly Guid _otherId = Guid.NewGuid();

        /// <summary>
        /// Creates a temporary SQLite database with two notification owners.
        /// </summary>
        public UnitTestModelHubUserNotification()
        {
            var path = Path.Combine(Path.GetTempPath(), $"kleenestar-notifications-{Guid.NewGuid():N}.db");
            ModelHub.DatabaseSettings = new DatabaseSettings
            {
                Provider = "Microsoft.Data.Sqlite",
                Assembly = "KleeneStar.Model.Sqlite",
                ConnectionString = $"Data Source={path};Pooling=False"
            };

            using var db = ModelHub.CreateDbContext();
            db.Database.EnsureCreated();
            db.Identities.AddRange
            (
                new Identity { Id = _ownerId, Name = "Owner", Email = "owner@kleenestar.test" },
                new Identity { Id = _otherId, Name = "Other", Email = "other@kleenestar.test" }
            );
            db.SaveChanges();
        }

        /// <summary>
        /// Removes the test database and restores the original connection settings.
        /// </summary>
        public void Dispose()
        {
            using var db = ModelHub.CreateDbContext();
            ModelHub.DatabaseSettings = _previous;
            db.Database.EnsureDeleted();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Verifies that only one concurrent reader reports a change while all readers get the entry.
        /// </summary>
        [Fact]
        public async Task ParallelOpensMarkTheEntryOnce()
        {
            // arrange
            var entry = new UserNotification { OwnerId = _ownerId, TitleKey = "event", MessageKey = "message" };
            ModelHub.Add(entry);
            var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var readers = Enumerable.Range(0, 8).Select(async _ =>
            {
                await start.Task;
                var result = ModelHub.OpenUserNotification(entry.Id, _ownerId, out var changed);
                return (result, changed);
            }).ToArray();

            // act
            start.SetResult();
            var results = await Task.WhenAll(readers);

            // validation
            Assert.Single(results, x => x.changed);
            Assert.All(results, x =>
            {
                Assert.Equal(entry.Id, x.result.Id);
                Assert.True(x.result.Read);
            });
            Assert.Equal(0, ModelHub.GetUnreadUserNotificationCount(_ownerId));
        }

        /// <summary>
        /// Verifies that equal timestamps preserve insertion order across the retention boundary.
        /// </summary>
        [Fact]
        public void RetentionKeepsTheNewestEntriesWhenTimestampsMatch()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            var created = DateTime.UtcNow;
            var entries = Enumerable.Range(0, 201).Select(i => new UserNotification
            {
                OwnerId = _ownerId,
                TitleKey = "event",
                MessageKey = i.ToString(),
                Created = created
            }).ToArray();
            db.UserNotifications.AddRange(entries.Take(200));
            db.SaveChanges();

            // act
            ModelHub.Add(entries.Last());
            var retained = ModelHub.GetUserNotifications(_ownerId);

            // validation
            Assert.Equal(entries.Skip(1).Reverse().Select(x => x.Id), retained.Select(x => x.Id));
            Assert.Equal(entries.Last().Id, Assert.Single(ModelHub.GetUserNotifications(_ownerId, limit: 1)).Id);
        }

        /// <summary>
        /// Verifies that repeated writes count only changed rows belonging to the caller.
        /// </summary>
        [Fact]
        public void ChangesAreScopedToTheOwnerAndSkipUnchangedRows()
        {
            // arrange
            var entry = new UserNotification { OwnerId = _ownerId, TitleKey = "event", MessageKey = "first" };
            ModelHub.Add(entry);
            ModelHub.Add(new UserNotification { OwnerId = _ownerId, TitleKey = "event", MessageKey = "second" });
            ModelHub.Add(new UserNotification { OwnerId = _otherId, TitleKey = "event", MessageKey = "other" });

            // act
            var foreign = ModelHub.OpenUserNotification(entry.Id, _otherId, out var changed);
            var refused = ModelHub.RemoveUserNotification(entry.Id, _otherId);
            var marked = ModelHub.MarkAllUserNotificationsRead(_ownerId);
            var repeated = ModelHub.MarkAllUserNotificationsRead(_ownerId);
            var removed = ModelHub.RemoveUserNotification(entry.Id, _ownerId);
            var missing = ModelHub.RemoveUserNotification(entry.Id, _ownerId);
            var cleared = ModelHub.RemoveUserNotifications(_ownerId);

            // validation
            Assert.Null(foreign);
            Assert.False(changed);
            Assert.False(refused);
            Assert.Equal(2, marked);
            Assert.Equal(0, repeated);
            Assert.True(removed);
            Assert.False(missing);
            Assert.Equal(1, cleared);
            Assert.Empty(ModelHub.GetUserNotifications(_ownerId));
            Assert.Equal(1, ModelHub.GetUnreadUserNotificationCount(_otherId));
        }
    }
}
