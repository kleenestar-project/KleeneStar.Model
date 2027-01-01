using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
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
        /// Returns a queryable collection of objects from the database, optionally filtered 
        /// by one or more predicate expressions.
        /// </summary>
        /// <remarks>
        /// The returned query is not executed until enumerated. Multiple predicates are combined
        /// using logical AND. The query includes related Workspace data for each object.
        /// </remarks>
        /// <param name="query">
        /// The query criteria used to filter the returned objects. Must not be null.
        /// </param>
        /// <returns>
        /// An enumeration representing the filtered collection of objects.
        /// </returns>
        public static IEnumerable<Object> GetObjects(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. GetObjects(query, db)]; // materialize query
        }

        /// <summary>
        /// Stamps the supplied kind onto every object of the supplied class whose kind
        /// differs. Called when a class changes its object kind, so the class stays the
        /// single source of the kind and the kind overviews immediately reflect the
        /// change.
        /// </summary>
        /// <param name="classId">The id of the class whose objects are aligned.</param>
        /// <param name="kind">The normalized kind key to stamp. Must not be null or empty.</param>
        /// <returns>The number of objects whose kind was changed.</returns>
        public static int AlignObjectKinds(System.Guid classId, string kind)
        {
            using var db = CreateDbContext();

            var stale = db.Objects
                .Where(x => x.ClassId == classId && x.Kind != kind)
                .ToList();

            foreach (var objectEntity in stale)
            {
                objectEntity.Kind = kind;
            }

            db.SaveChanges();

            return stale.Count;
        }

        /// <summary>
        /// Returns a queryable collection of objects from the database, optionally filtered 
        /// by one or more predicate expressions.
        /// </summary>
        /// <param name="query">
        /// The query criteria used to filter the returned objects. Must not be null.
        /// </param>
        /// <param name="context">
        /// The context in which the query is executed. Provides additional information or constraints 
        /// for the retrieval operation. Cannot be null.
        /// </param>
        /// <returns>
        /// An enumeration representing the filtered collection of objects.
        /// </returns>
        public static IEnumerable<Object> GetObjects(IQuery<Object> query, KleeneStarDbContext context)
        {
            var data = context.Objects
                .AsNoTracking()
                .Include(x => x.Workspace)
                .Include(x => x.Parent);

            return query.Apply(data); // none materialize query
        }

        /// <summary>
        /// Returns the number of objects that satisfy the supplied query without
        /// materializing a single row.
        /// </summary>
        /// <remarks>
        /// The count runs against the bare object set - none of the includes
        /// <see cref="GetObjects(IQuery{Object}, KleeneStarDbContext)"/> adds are needed for
        /// a count, and asking for them would drag the workspace and parent rows across for
        /// nothing. Callers must leave paging off the query; a query carrying
        /// <c>WithPaging</c> counts the page rather than the whole result.
        /// </remarks>
        /// <param name="query">The query criteria used to filter the counted objects.</param>
        /// <returns>The number of matching objects.</returns>
        public static int CountObjects(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return query.Apply(db.Objects.AsNoTracking()).Count();
        }

        /// <summary>
        /// Returns the ids of the classes the objects that satisfy the supplied query belong
        /// to, without loading the objects.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The distinct class ids.</returns>
        public static IReadOnlyList<System.Guid> GetObjectClassIds(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. query.Apply(db.Objects.AsNoTracking()).Select(x => x.ClassId).Distinct()];
        }

        /// <summary>
        /// Returns the ids of the objects that satisfy the supplied query, without loading the
        /// objects.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The ids.</returns>
        public static IReadOnlyList<System.Guid> GetObjectIds(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. query.Apply(db.Objects.AsNoTracking()).Select(x => x.Id)];
        }

        /// <summary>
        /// Returns the texts of the objects that satisfy the supplied query, without loading the
        /// objects and what they refer to.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The texts.</returns>
        public static IReadOnlyList<ObjectText> GetObjectTexts(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. query.Apply(db.Objects.AsNoTracking())
                .Select(x => new ObjectText(x.Id, x.ClassId, x.Key, x.Summary, x.Description, x.Updated))];
        }

        /// <summary>
        /// Returns the objects that satisfy the supplied query with nothing but their id, their
        /// class and when they were created and last changed - what a clock needs of many objects.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The objects; every other property is left at its default.</returns>
        public static IReadOnlyList<Object> GetObjectStamps(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. query.Apply(db.Objects.AsNoTracking())
                .Select(x => new { x.Id, x.ClassId, x.Created, x.Updated })
                .AsEnumerable()
                .Select(x => new Object(x.Id) { ClassId = x.ClassId, Created = x.Created, Updated = x.Updated })];
        }

        /// <summary>
        /// Returns the distinct parent ids of the objects that satisfy the supplied query,
        /// without loading the objects; objects without a parent contribute nothing.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The distinct parent ids.</returns>
        public static IReadOnlyList<System.Guid> GetObjectParentIds(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return [.. query.Apply(db.Objects.AsNoTracking())
                .Where(x => x.ParentId != null)
                .Select(x => x.ParentId.Value)
                .Distinct()];
        }

        /// <summary>
        /// Counts the objects that satisfy the supplied query per parent, without loading the
        /// objects; objects without a parent are not counted.
        /// </summary>
        /// <param name="query">The query criteria. Paging must be left off.</param>
        /// <returns>The number of matching objects by parent id.</returns>
        public static IReadOnlyDictionary<System.Guid, int> CountObjectsByParent(IQuery<Object> query)
        {
            using var db = CreateDbContext();

            return query.Apply(db.Objects.AsNoTracking())
                .Where(x => x.ParentId != null)
                .GroupBy(x => x.ParentId.Value)
                .Select(x => new { Parent = x.Key, Count = x.Count() })
                .ToDictionary(x => x.Parent, x => x.Count);
        }

        /// <summary>
        /// Returns the parent link of every object of the installation - id, parent, workspace
        /// and last change - and nothing else.
        /// </summary>
        /// <remarks>
        /// The hierarchy verifier walks the whole parent relation once per start. Reading it
        /// through <see cref="GetObjects(IQuery{Object})"/> would load every object with its
        /// workspace and parent rows; the projection reads four columns. Unnarrowed by design:
        /// the tree is the installation's, not a caller's.
        /// </remarks>
        /// <returns>The links, in no particular order.</returns>
        public static IReadOnlyList<(System.Guid Id, System.Guid? ParentId, System.Guid WorkspaceId, System.DateTime Updated)> GetObjectHierarchy()
        {
            using var db = CreateDbContext();

            return [.. db.Objects
                .AsNoTracking()
                .Select(x => new { x.Id, x.ParentId, x.WorkspaceId, x.Updated })
                .AsEnumerable()
                .Select(x => (x.Id, x.ParentId, x.WorkspaceId, x.Updated))];
        }

        /// <summary>
        /// Adds the specified object to the database if it does not already exist.
        /// </summary>
        /// <remarks>
        /// If a object with the same key (case-insensitive) already exists in the 
        /// database, this method does nothing.
        /// </remarks>
        /// <param name="objectEntry">
        /// The object to add. The object's id property is used to determine uniqueness. 
        /// Cannot be null.
        /// </param>
        public static void Add(Object objectEntry)
        {
            System.ArgumentNullException.ThrowIfNull(objectEntry);

            using var db = CreateDbContext();

            var query = new Query<Object>()
                .WhereEquals(x => x.Id, objectEntry.Id);

            if (query.Apply(db.Objects).Any())
            {
                return;
            }

            db.AddEntity(objectEntry);

            // persist changes
            db.SaveChanges();
        }

        /// <summary>
        /// Updates the specified object in the database.
        /// </summary>
        /// <param name="objectEntry">
        /// The object to update. Cannot be null.
        /// </param>
        public static void Update(Object objectEntry)
        {
            System.ArgumentNullException.ThrowIfNull(objectEntry);

            using var db = CreateDbContext();

            db.UpdateEntity(objectEntry);

            // persist changes
            db.SaveChanges();
        }

        /// <summary>
        /// Removes the specified object from the data store if it exists.
        /// </summary>
        /// <param name="objectEntry">
        /// The object entity to remove.
        /// </param>
        public static void Remove(Object objectEntry)
        {
            System.ArgumentNullException.ThrowIfNull(objectEntry);

            using var db = CreateDbContext();

            db.RemoveEntity(objectEntry);

            // persist changes
            db.SaveChanges();
        }
    }
}
