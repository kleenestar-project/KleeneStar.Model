using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// The service portals of the model.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns all service portals, ordered by name.
        /// </summary>
        /// <returns>The portals.</returns>
        public static IReadOnlyList<ServicePortal> GetServicePortals()
        {
            using var db = CreateDbContext();

            return [.. db.ServicePortals.AsNoTracking().AsEnumerable().OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)];
        }

        /// <summary>
        /// Adds a service portal.
        /// </summary>
        /// <param name="portal">The portal.</param>
        public static void Add(ServicePortal portal)
        {
            ArgumentNullException.ThrowIfNull(portal);

            using var db = CreateDbContext();
            db.ServicePortals.Add(portal);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates a service portal.
        /// </summary>
        /// <param name="portal">The portal.</param>
        public static void Update(ServicePortal portal)
        {
            ArgumentNullException.ThrowIfNull(portal);

            using var db = CreateDbContext();
            db.ServicePortals.Update(portal);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes a service portal.
        /// </summary>
        /// <param name="portal">The portal.</param>
        public static void Remove(ServicePortal portal)
        {
            ArgumentNullException.ThrowIfNull(portal);

            using var db = CreateDbContext();
            db.ServicePortals.Remove(portal);
            db.SaveChanges();
        }
    }
}
