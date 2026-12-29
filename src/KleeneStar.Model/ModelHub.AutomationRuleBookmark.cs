using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Reads and writes the automation rule bookmarks: the favorite marks an identity sets on rules.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the ids of the rules an identity has marked as favorites.
        /// </summary>
        /// <param name="ownerId">The id of the owning identity.</param>
        /// <returns>The ids of the favorite rules. The set may be empty.</returns>
        public static IReadOnlySet<Guid> GetFavoriteAutomationRuleIds(Guid ownerId)
        {
            using var db = CreateDbContext();

            return db.AutomationRuleBookmarks
                .AsNoTracking()
                .Where(x => x.OwnerId == ownerId && x.Favorite)
                .Select(x => x.RuleId)
                .ToHashSet();
        }

        /// <summary>
        /// Sets the favorite mark of a rule for an identity, inserting or updating the bookmark.
        /// </summary>
        /// <param name="ownerId">The id of the owning identity.</param>
        /// <param name="ruleId">The id of the rule.</param>
        /// <param name="favorite">The new state of the favorite mark.</param>
        /// <returns>The persisted bookmark, or <see langword="null"/> when the owner or the rule does not exist.</returns>
        public static AutomationRuleBookmark UpsertAutomationRuleBookmark(Guid ownerId, Guid ruleId, bool favorite)
        {
            return AddOrChange(db =>
            {
                var ownerExists = db.Identities.AsNoTracking().Any(i => i.Id == ownerId);
                var ruleExists = db.AutomationRules.AsNoTracking().Any(w => w.Id == ruleId);
                if (!ownerExists || !ruleExists)
                {
                    return null;
                }

                var now = DateTime.UtcNow;
                var bookmark = db.AutomationRuleBookmarks
                    .FirstOrDefault(x => x.OwnerId == ownerId && x.RuleId == ruleId);

                if (bookmark is null)
                {
                    bookmark = new AutomationRuleBookmark
                    {
                        OwnerId = ownerId,
                        RuleId = ruleId,
                        Favorite = favorite,
                        Created = now,
                        Updated = now
                    };

                    db.AutomationRuleBookmarks.Add(bookmark);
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
