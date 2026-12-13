using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with the in-app notifications listed in the
    /// notification center.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// The largest number of notifications kept per identity. Older ones are dropped as
        /// new ones arrive, so a long-running installation does not accumulate an unbounded
        /// history nobody reads.
        /// </summary>
        private const int NotificationRetention = 200;

        /// <summary>
        /// Returns the notifications addressed to the given identity, newest first.
        /// </summary>
        /// <param name="ownerId">The addressed identity.</param>
        /// <param name="unreadOnly">Whether to return only the ones not yet seen.</param>
        /// <param name="limit">The largest number of rows to return; 0 for all of them.</param>
        /// <returns>A materialized collection of notifications (possibly empty).</returns>
        public static IEnumerable<UserNotification> GetUserNotifications(Guid ownerId, bool unreadOnly = false, int limit = 0)
        {
            if (ownerId == Guid.Empty)
            {
                return [];
            }

            using var db = CreateDbContext();

            var query = QueryUserNotifications(db, ownerId, unreadOnly);

            return limit > 0 ? [.. query.Take(limit)] : [.. query];
        }

        /// <summary>
        /// Selects the owner's notifications in a stable order for paging and retention.
        /// </summary>
        /// <param name="db">The context used to execute the query.</param>
        /// <param name="ownerId">The identity whose notifications are requested.</param>
        /// <param name="unreadOnly">Whether to exclude entries that have already been read.</param>
        /// <returns>The matching entries ordered by creation time and then by insertion order.</returns>
        public static IQueryable<UserNotification> QueryUserNotifications(KleeneStarDbContext db, Guid ownerId, bool unreadOnly = false)
        {
            var query = db.UserNotifications
                .AsNoTracking()
                .Where(x => ownerId != Guid.Empty && x.OwnerId == ownerId);

            if (unreadOnly)
            {
                query = query.Where(x => !x.Read);
            }

            return query.OrderByDescending(x => x.Created).ThenByDescending(x => x.RawId);
        }

        /// <summary>
        /// Returns how many notifications the given identity has not seen yet.
        /// </summary>
        /// <param name="ownerId">The addressed identity.</param>
        /// <returns>The number of unread notifications.</returns>
        public static int GetUnreadUserNotificationCount(Guid ownerId)
        {
            if (ownerId == Guid.Empty)
            {
                return 0;
            }

            using var db = CreateDbContext();

            return db.UserNotifications
                .AsNoTracking()
                .Count(x => x.OwnerId == ownerId && !x.Read);
        }

        /// <summary>
        /// Adds a notification and trims the addressee's history back to
        /// <see cref="NotificationRetention"/> entries.
        /// </summary>
        /// <param name="notification">The notification to add.</param>
        public static void Add(UserNotification notification)
        {
            ArgumentNullException.ThrowIfNull(notification);

            using var db = CreateDbContext();

            db.UserNotifications.Add(notification);
            db.SaveChanges();

            var surplus = QueryUserNotifications(db, notification.OwnerId).Skip(NotificationRetention);
            DeleteNotifications(db, surplus);
        }

        /// <summary>
        /// Retrieves the owner's notification and marks it as read on first access.
        /// </summary>
        /// <param name="notificationId">The id of the notification.</param>
        /// <param name="ownerId">
        /// The identity the notification must belong to; a row owned by somebody else is left
        /// untouched.
        /// </param>
        /// <param name="changed">Indicates whether this call marked the notification as read.</param>
        /// <returns>The notification or <see langword="null"/> if the owner has no such entry.</returns>
        public static UserNotification OpenUserNotification(Guid notificationId, Guid ownerId, out bool changed)
        {
            changed = false;

            if (ownerId == Guid.Empty)
            {
                return null;
            }

            using var db = CreateDbContext();

            var owned = db.UserNotifications.Where(x => x.Id == notificationId && x.OwnerId == ownerId);
            var existing = owned.AsNoTracking().FirstOrDefault();

            if (existing is null || existing.Read)
            {
                return existing;
            }

            // only the first reader changes the stored flag
            changed = MarkNotificationsRead(db, owned.Where(x => x.RawId == existing.RawId)) > 0;
            if (!changed)
            {
                // another request may have read or removed the entry
                return owned.AsNoTracking().FirstOrDefault();
            }

            existing.Read = true;

            return existing;
        }

        /// <summary>
        /// Marks every notification of the given identity as seen.
        /// </summary>
        /// <param name="ownerId">The addressed identity.</param>
        /// <returns>The number of notifications that changed.</returns>
        public static int MarkAllUserNotificationsRead(Guid ownerId)
        {
            if (ownerId == Guid.Empty)
            {
                return 0;
            }

            using var db = CreateDbContext();

            return MarkNotificationsRead(db, db.UserNotifications.Where(x => x.OwnerId == ownerId));
        }

        /// <summary>
        /// Marks only entries that are still unread when the database executes the update.
        /// </summary>
        /// <param name="db">The context that owns the query.</param>
        /// <param name="notifications">The entries selected for the current owner.</param>
        /// <returns>The number of entries marked as read.</returns>
        private static int MarkNotificationsRead(KleeneStarDbContext db, IQueryable<UserNotification> notifications)
        {
            var unread = notifications.Where(x => !x.Read);

            if (db.Database.IsRelational())
            {
                var count = unread.ExecuteUpdate(s => s.SetProperty(x => x.Read, true));
                if (count > 0)
                {
                    EntityVersions.Advance([typeof(UserNotification)]);
                }

                return count;
            }

            foreach (var notification in unread)
            {
                notification.Read = true;
            }

            return db.SaveChanges();
        }

        /// <summary>
        /// Removes a single notification.
        /// </summary>
        /// <param name="notificationId">The id of the notification.</param>
        /// <param name="ownerId">
        /// The identity the notification must belong to; a row owned by somebody else is left
        /// untouched.
        /// </param>
        /// <returns>True if the notification belonged to the owner and was removed.</returns>
        public static bool RemoveUserNotification(Guid notificationId, Guid ownerId)
        {
            if (ownerId == Guid.Empty)
            {
                return false;
            }

            using var db = CreateDbContext();

            var owned = db.UserNotifications.Where(x => x.Id == notificationId && x.OwnerId == ownerId);

            return DeleteNotifications(db, owned) > 0;
        }

        /// <summary>
        /// Removes every notification of the given identity.
        /// </summary>
        /// <param name="ownerId">The addressed identity.</param>
        /// <returns>The number of notifications that were removed.</returns>
        public static int RemoveUserNotifications(Guid ownerId)
        {
            if (ownerId == Guid.Empty)
            {
                return 0;
            }

            using var db = CreateDbContext();

            return DeleteNotifications(db, db.UserNotifications.Where(x => x.OwnerId == ownerId));
        }

        /// <summary>
        /// Removes matching entries and counts only rows still present at deletion time.
        /// </summary>
        /// <param name="db">The context that owns the query.</param>
        /// <param name="notifications">The entries selected for the current owner.</param>
        /// <returns>The number of removed entries.</returns>
        private static int DeleteNotifications(KleeneStarDbContext db, IQueryable<UserNotification> notifications)
        {
            if (db.Database.IsRelational())
            {
                var count = notifications.ExecuteDelete();
                if (count > 0)
                {
                    EntityVersions.Advance([typeof(UserNotification)]);
                }

                return count;
            }

            db.UserNotifications.RemoveRange(notifications.AsTracking().ToList());

            return db.SaveChanges();
        }
    }
}
