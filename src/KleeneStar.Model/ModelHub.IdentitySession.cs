using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with the devices and browsers that are currently
    /// signed in with an identity.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the sessions of the given identity, the current device first and the
        /// remaining ones ordered by their last activity.
        /// </summary>
        /// <param name="ownerId">The signed-in identity.</param>
        /// <returns>A materialized collection of sessions (possibly empty).</returns>
        public static IEnumerable<IdentitySession> GetIdentitySessions(Guid ownerId)
        {
            if (ownerId == Guid.Empty)
            {
                return [];
            }

            using var db = CreateDbContext();

            return [.. db.IdentitySessions
                .AsNoTracking()
                .Where(x => x.OwnerId == ownerId && x.Expires > DateTime.UtcNow)
                .OrderByDescending(x => x.LastActive)];
        }

        /// <summary>
        /// Returns a single session by its id, or <see langword="null"/> when no such session exists.
        /// </summary>
        /// <param name="sessionId">The id of the session.</param>
        /// <returns>The session, or <see langword="null"/>.</returns>
        public static IdentitySession GetIdentitySession(Guid sessionId)
        {
            if (sessionId == Guid.Empty)
            {
                return null;
            }

            using var db = CreateDbContext();

            return db.IdentitySessions
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == sessionId);
        }

        /// <summary>
        /// Adds the specified session to the database if it does not already exist.
        /// </summary>
        /// <param name="session">The session to add.</param>
        public static void Add(IdentitySession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            using var db = CreateDbContext();

            if (db.IdentitySessions.Any(x => x.Id == session.Id))
            {
                return;
            }

            db.IdentitySessions.Add(session);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes the session with the specified id, ending the login on that device.
        /// </summary>
        /// <param name="sessionId">The id of the session to end.</param>
        public static void RemoveIdentitySession(Guid sessionId)
        {
            using var db = CreateDbContext();

            var existing = db.IdentitySessions.FirstOrDefault(x => x.Id == sessionId);

            if (existing is null)
            {
                return;
            }

            db.IdentitySessions.Remove(existing);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes every session of the given identity except the one the request is served
        /// to, signing the account out everywhere else.
        /// </summary>
        /// <param name="ownerId">The signed-in identity.</param>
        /// <param name="currentGrantId">The grant of the login that is kept.</param>
        /// <returns>The sessions that were removed, whose grants the caller revokes.</returns>
        public static IReadOnlyList<IdentitySession> RemoveOtherIdentitySessions(Guid ownerId, string currentGrantId)
        {
            if (ownerId == Guid.Empty)
            {
                return [];
            }

            using var db = CreateDbContext();

            var others = db.IdentitySessions
                .Where(x => x.OwnerId == ownerId && x.GrantId != currentGrantId)
                .ToList();

            if (others.Count == 0)
            {
                return [];
            }

            db.IdentitySessions.RemoveRange(others);
            db.SaveChanges();

            return others;
        }

        /// <summary>
        /// Returns the session of a grant, or <see langword="null"/> when none was recorded.
        /// </summary>
        /// <param name="grantId">The grant.</param>
        /// <returns>The session, or <see langword="null"/>.</returns>
        public static IdentitySession GetIdentitySessionByGrant(string grantId)
        {
            if (string.IsNullOrEmpty(grantId))
            {
                return null;
            }

            using var db = CreateDbContext();

            return db.IdentitySessions
                .AsNoTracking()
                .FirstOrDefault(x => x.GrantId == grantId);
        }

        /// <summary>
        /// Records that a grant made a request: creates its session the first time, moves its
        /// last activity forward afterwards.
        /// </summary>
        /// <param name="session">The session as the request describes it.</param>
        /// <returns>The stored session.</returns>
        public static IdentitySession TouchIdentitySession(IdentitySession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            return AddOrChange(db =>
            {
                var existing = db.IdentitySessions.FirstOrDefault(x => x.GrantId == session.GrantId);

                if (existing is null)
                {
                    db.IdentitySessions.Add(session);
                    db.SaveChanges();

                    return session;
                }

                existing.LastActive = session.LastActive;
                existing.IpAddress = session.IpAddress ?? existing.IpAddress;
                db.SaveChanges();

                return existing;
            });
        }

        /// <summary>
        /// Removes the session of a grant.
        /// </summary>
        /// <param name="grantId">The grant.</param>
        /// <returns>The removed session, or <see langword="null"/> when none was recorded.</returns>
        public static IdentitySession RemoveIdentitySessionByGrant(string grantId)
        {
            if (string.IsNullOrEmpty(grantId))
            {
                return null;
            }

            using var db = CreateDbContext();

            var existing = db.IdentitySessions.FirstOrDefault(x => x.GrantId == grantId);

            if (existing is null)
            {
                return null;
            }

            db.IdentitySessions.Remove(existing);
            db.SaveChanges();

            return existing;
        }

        /// <summary>
        /// Removes the sessions whose grant has ended - they sign nobody in any more and only
        /// clutter the list.
        /// </summary>
        /// <returns>The number of sessions removed.</returns>
        public static int RemoveExpiredIdentitySessions()
        {
            using var db = CreateDbContext();

            var expired = db.IdentitySessions
                .Where(x => x.Expires <= DateTime.UtcNow)
                .ToList();

            if (expired.Count == 0)
            {
                return 0;
            }

            db.IdentitySessions.RemoveRange(expired);
            db.SaveChanges();

            return expired.Count;
        }
    }
}
