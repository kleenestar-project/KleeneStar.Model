using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    internal static partial class ModelHub
    {
        /// <summary>
        /// Reads all shares with groups and organizations.
        /// </summary>
        /// <returns>The entries.</returns>
        public static IReadOnlyList<ObjectAudienceShare> GetObjectAudienceShares()
        {
            using var db = CreateDbContext();

            return [.. db.ObjectAudienceShares.AsNoTracking().AsEnumerable().OrderBy(x => x.Created)];
        }

        /// <summary>
        /// Adds one of the shares with groups and organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Add(ObjectAudienceShare entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.ObjectAudienceShares.Add(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates one of the shares with groups and organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Update(ObjectAudienceShare entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.ObjectAudienceShares.Update(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes one of the shares with groups and organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Remove(ObjectAudienceShare entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.ObjectAudienceShares.Remove(entity);
            db.SaveChanges();
        }
    }
}
