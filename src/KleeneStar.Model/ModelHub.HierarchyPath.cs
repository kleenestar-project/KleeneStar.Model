using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebIndex.Queries;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with the KleeneStar.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the user-defined hierarchy paths from the database matching the given criteria.
        /// </summary>
        /// <param name="query">
        /// The query criteria used to filter the returned paths. Must not be null.
        /// </param>
        /// <returns>
        /// An enumeration representing the filtered collection of paths.
        /// </returns>
        public static IEnumerable<HierarchyPath> GetHierarchyPaths(IQuery<HierarchyPath> query)
        {
            using var db = CreateDbContext();

            return [.. GetHierarchyPaths(query, db)]; // materialize query
        }

        /// <summary>
        /// Returns the user-defined hierarchy paths from the database matching the given criteria.
        /// </summary>
        /// <param name="query">
        /// The query criteria used to filter the returned paths. Must not be null.
        /// </param>
        /// <param name="context">
        /// The context in which the query is executed. Provides additional information or constraints
        /// for the retrieval operation. Cannot be null.
        /// </param>
        /// <returns>
        /// An enumeration representing the filtered collection of paths.
        /// </returns>
        public static IEnumerable<HierarchyPath> GetHierarchyPaths(IQuery<HierarchyPath> query, KleeneStarDbContext context)
        {
            var data = context.HierarchyPaths
                .AsNoTracking();

            return query.Apply(data); // none materialize query
        }

        /// <summary>
        /// Adds the specified hierarchy path to the database if it does not already exist.
        /// </summary>
        /// <remarks>
        /// If a path with the same id already exists in the database, this method does nothing.
        /// </remarks>
        /// <param name="pathEntry">
        /// The path to add. The path's id property is used to determine uniqueness.
        /// Cannot be null.
        /// </param>
        public static void Add(HierarchyPath pathEntry)
        {
            ArgumentNullException.ThrowIfNull(pathEntry);

            using var db = CreateDbContext();

            var query = new Query<HierarchyPath>()
                .WhereEquals(x => x.Id, pathEntry.Id);

            if (query.Apply(db.HierarchyPaths).Any())
            {
                return;
            }

            db.AddEntity(pathEntry);

            // persist changes
            db.SaveChanges();
        }

        /// <summary>
        /// Updates the specified hierarchy path in the database.
        /// </summary>
        /// <param name="pathEntry">
        /// The path to update. Cannot be null.
        /// </param>
        public static void Update(HierarchyPath pathEntry)
        {
            ArgumentNullException.ThrowIfNull(pathEntry);

            using var db = CreateDbContext();

            db.UpdateEntity(pathEntry);

            // persist changes
            db.SaveChanges();
        }

        /// <summary>
        /// Removes the specified hierarchy path from the data store if it exists.
        /// </summary>
        /// <param name="pathEntry">
        /// The path entity to remove.
        /// </param>
        public static void Remove(HierarchyPath pathEntry)
        {
            ArgumentNullException.ThrowIfNull(pathEntry);

            using var db = CreateDbContext();

            db.RemoveEntity(pathEntry);

            // persist changes
            db.SaveChanges();
        }
    }
}
