using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Reads and writes the insight bookmarks: the favorite marks an identity sets on insights.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the ids of the insights an identity has marked as favorites.
        /// </summary>
        /// <param name="ownerId">The id of the owning identity.</param>
        /// <returns>The ids of the favorite insights. The set may be empty.</returns>
        public static IReadOnlySet<Guid> GetFavoriteInsightIds(Guid ownerId)
        {
            using var db = CreateDbContext();

            return db.InsightBookmarks
                .AsNoTracking()
                .Where(x => x.OwnerId == ownerId && x.Favorite)
                .Select(x => x.InsightId)
                .ToHashSet();
        }

        /// <summary>
        /// Sets the favorite mark of an insight for an identity, inserting or updating the bookmark.
        /// </summary>
        /// <param name="ownerId">The id of the owning identity.</param>
        /// <param name="insightId">The id of the insight.</param>
        /// <param name="favorite">The new state of the favorite mark.</param>
        /// <returns>The persisted bookmark, or <see langword="null"/> when the owner or the insight does not exist.</returns>
        public static InsightBookmark UpsertInsightBookmark(Guid ownerId, Guid insightId, bool favorite)
        {
            return AddOrChange(db =>
            {
                var ownerExists = db.Identities.AsNoTracking().Any(i => i.Id == ownerId);
                var insightExists = db.Insights.AsNoTracking().Any(w => w.Id == insightId);
                if (!ownerExists || !insightExists)
                {
                    return null;
                }

                var now = DateTime.UtcNow;
                var bookmark = db.InsightBookmarks
                    .FirstOrDefault(x => x.OwnerId == ownerId && x.InsightId == insightId);

                if (bookmark is null)
                {
                    bookmark = new InsightBookmark
                    {
                        OwnerId = ownerId,
                        InsightId = insightId,
                        Favorite = favorite,
                        Created = now,
                        Updated = now
                    };

                    db.InsightBookmarks.Add(bookmark);
                }
                else
                {
                    bookmark.Favorite = favorite;
                    bookmark.Updated = now;
                }

                db.SaveChanges();

                return bookmark;
            });
        }
    }
}
