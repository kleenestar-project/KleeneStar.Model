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
        /// Reads all organizations.
        /// </summary>
        /// <returns>The entries.</returns>
        public static IReadOnlyList<Organization> GetOrganizations()
        {
            using var db = CreateDbContext();

            return [.. db.Organizations.AsNoTracking().AsEnumerable().OrderBy(x => x.Name)];
        }

        /// <summary>
        /// Adds one of the organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Add(Organization entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.Organizations.Add(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates one of the organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Update(Organization entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.Organizations.Update(entity);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes one of the organizations.
        /// </summary>
        /// <param name="entity">The entry.</param>
        public static void Remove(Organization entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            using var db = CreateDbContext();
            db.Organizations.Remove(entity);
            db.SaveChanges();
        }
    }
}
