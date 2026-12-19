using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebIndex.Queries;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with <see cref="Sprint"/> entries and the
    /// <see cref="ObjectPlanning"/> rows that place objects in sprints and the backlog.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the sprints that match the given query criteria, opening a
        /// short-lived DbContext for the call.
        /// </summary>
        /// <param name="query">The query criteria. Must not be null.</param>
        /// <returns>The matching sprints, materialized.</returns>
        public static IEnumerable<Sprint> GetSprints(IQuery<Sprint> query)
        {
            using var db = CreateDbContext();

            return [.. GetSprints(query, db)];
        }

        /// <summary>
        /// Returns the sprints that match the given query criteria, using the supplied
        /// <paramref name="context"/>. Includes the workspace navigation property.
        /// </summary>
        /// <param name="query">The query criteria. Must not be null.</param>
        /// <param name="context">The query context.</param>
        /// <returns>The matching sprints.</returns>
        public static IEnumerable<Sprint> GetSprints(IQuery<Sprint> query, KleeneStarDbContext context)
        {
            var data = context.Sprints
                .Include(x => x.Workspace)
                .AsNoTracking();

            return query.Apply(data);
        }

        /// <summary>
        /// Inserts the given sprint if no record with the same <see cref="Sprint.Id"/>
        /// already exists.
        /// </summary>
        /// <param name="sprintEntry">The sprint to add. Cannot be null.</param>
        public static void Add(Sprint sprintEntry)
        {
            ArgumentNullException.ThrowIfNull(sprintEntry);

            using var db = CreateDbContext();

            var query = new Query<Sprint>()
                .WhereEquals(x => x.Id, sprintEntry.Id);

            if (query.Apply(db.Sprints).Any())
            {
                return;
            }

            db.AddEntity(sprintEntry);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates the scalar properties of the existing sprint identified by
        /// <see cref="Sprint.Id"/>.
        /// </summary>
        /// <param name="sprintEntry">The sprint holding the updated values. Cannot be null.</param>
        public static void Update(Sprint sprintEntry)
        {
            ArgumentNullException.ThrowIfNull(sprintEntry);

            using var db = CreateDbContext();

            var query = new Query<Sprint>()
                .WhereEquals(x => x.Id, sprintEntry.Id);

            var dbEntry = query.Apply(db.Sprints).FirstOrDefault();

            if (dbEntry is null)
            {
                return;
            }

            dbEntry.Name = sprintEntry.Name;
            dbEntry.Goal = sprintEntry.Goal;
            dbEntry.State = sprintEntry.State;
            dbEntry.Start = sprintEntry.Start;
            dbEntry.End = sprintEntry.End;
            dbEntry.Capacity = sprintEntry.Capacity;
            dbEntry.Updated = DateTime.UtcNow;

            db.SaveChanges();
        }

        /// <summary>
        /// Removes the sprint identified by <see cref="Sprint.Id"/> and moves the
        /// objects committed to it back to the product backlog of their workspace.
        /// </summary>
        /// <param name="sprintEntry">The sprint to remove. Cannot be null.</param>
        public static void Remove(Sprint sprintEntry)
        {
            ArgumentNullException.ThrowIfNull(sprintEntry);

            using var db = CreateDbContext();

            var query = new Query<Sprint>()
                .WhereEquals(x => x.Id, sprintEntry.Id);

            var dbEntry = query.Apply(db.Sprints).FirstOrDefault();

            if (dbEntry is null)
            {
                return;
            }

            // move committed objects back to the backlog before the sprint disappears,
            // so their ranks restart cleanly behind the existing backlog items
            var workspaceId = dbEntry.WorkspaceId;
            var backlogTail = db.ObjectPlannings
                .Where(p => p.SprintId == null && db.Objects.Any(o => o.Id == p.ObjectId && o.WorkspaceId == workspaceId))
                .Select(p => (int?)p.Rank)
                .Max() ?? 0;

            var committed = PlanningGroup(db, dbEntry.WorkspaceId, dbEntry.Id);

            foreach (var (_, planning) in committed)
            {
                planning.SprintId = null;
                planning.Rank = ++backlogTail;
            }

            db.Remove(dbEntry);
            db.SaveChanges();
        }

        /// <summary>
        /// Returns the planning rows of the objects of the given workspace, keyed by object id.
        /// An object without a row sits in the backlog, unranked.
        /// </summary>
        /// <param name="workspaceId">The owning workspace id.</param>
        /// <returns>The planning rows, materialized and not tracked.</returns>
        public static IReadOnlyDictionary<Guid, ObjectPlanning> GetPlanning(Guid workspaceId)
        {
            using var db = CreateDbContext();

            return db.ObjectPlannings
                .AsNoTracking()
                .Where(p => db.Objects.Any(o => o.Id == p.ObjectId && o.WorkspaceId == workspaceId))
                .ToDictionary(x => x.ObjectId);
        }

        /// <summary>
        /// Returns the planning row of the given object, or <see langword="null"/> when the
        /// object has none (it sits in the backlog, unranked).
        /// </summary>
        /// <param name="objectId">The object id.</param>
        /// <returns>The planning row, not tracked, or <see langword="null"/>.</returns>
        public static ObjectPlanning GetObjectPlanning(Guid objectId)
        {
            using var db = CreateDbContext();

            return db.ObjectPlannings
                .AsNoTracking()
                .FirstOrDefault(x => x.ObjectId == objectId);
        }

        /// <summary>
        /// Returns the objects of the given workspace that belong to the given sprint —
        /// or, when <paramref name="sprintId"/> is <see langword="null"/>, the product
        /// backlog of the workspace — ordered by rank.
        /// </summary>
        /// <remarks>
        /// The backlog holds the objects of the issue kind without a sprint and every object
        /// planned into the backlog explicitly (<see cref="PlanningGroup"/>).
        /// </remarks>
        /// <param name="workspaceId">The owning workspace id.</param>
        /// <param name="sprintId">The sprint id, or <see langword="null"/> for the backlog.</param>
        /// <returns>The matching objects, materialized and ordered by rank.</returns>
        public static IReadOnlyList<Entities.Object> GetObjectsBySprint(Guid workspaceId, Guid? sprintId)
        {
            using var db = CreateDbContext();

            var members = PlanningGroup(db, workspaceId, sprintId)
                .Select(x => x.ObjectId)
                .ToList();
            var objects = db.Objects
                .AsNoTracking()
                .Where(x => members.Contains(x.Id))
                .ToDictionary(x => x.Id);

            return [.. members.Where(objects.ContainsKey).Select(x => objects[x])];
        }

        /// <summary>
        /// Moves the object identified by <paramref name="objectId"/> into the given
        /// sprint (or back to the backlog when <paramref name="sprintId"/> is
        /// <see langword="null"/>) and re-ranks both the source and the target group so
        /// the ranks stay dense and 1-based.
        /// </summary>
        /// <param name="objectId">The object to move.</param>
        /// <param name="sprintId">The target sprint, or <see langword="null"/> for the backlog.</param>
        /// <param name="rank">The requested 1-based rank in the target group, or
        /// <see langword="null"/> to append at the end.</param>
        public static void SetObjectSprint(Guid objectId, Guid? sprintId, int? rank)
        {
            using var db = CreateDbContext();

            var objectEntry = db.Objects.FirstOrDefault(x => x.Id == objectId);

            if (objectEntry is null)
            {
                return;
            }

            var planning = db.ObjectPlannings.FirstOrDefault(x => x.ObjectId == objectId);

            if (planning is null)
            {
                planning = new ObjectPlanning { ObjectId = objectId };
                db.ObjectPlannings.Add(planning);
            }

            var sourceSprintId = planning.SprintId;

            // re-rank the group the object leaves
            if (sourceSprintId != sprintId)
            {
                var source = PlanningGroup(db, objectEntry.WorkspaceId, sourceSprintId, objectId);

                for (var i = 0; i < source.Count; i++)
                {
                    source[i].Planning.Rank = i + 1;
                }
            }

            // insert into the target group at the requested position (append by default)
            var target = PlanningGroup(db, objectEntry.WorkspaceId, sprintId, objectId)
                .Select(x => x.Planning)
                .ToList();

            var index = Math.Clamp(rank ?? target.Count + 1, 1, target.Count + 1) - 1;
            target.Insert(index, planning);

            for (var i = 0; i < target.Count; i++)
            {
                target[i].Rank = i + 1;
            }

            planning.SprintId = sprintId;
            objectEntry.Updated = DateTime.UtcNow;

            db.SaveChanges();
        }

        /// <summary>
        /// Returns the members of a planning group of a workspace - a sprint, or the backlog -
        /// in rank order, each with its planning row, tracked by the supplied context.
        /// </summary>
        /// <remarks>
        /// A sprint holds the objects planned into it. The backlog holds the objects planned
        /// into the backlog and the objects of the issue kind that were never planned: those
        /// are the backlog's unranked members, and a re-rank gives them a row (added to the
        /// context), so the ranks the views show and the ranks stored agree. Objects of other
        /// kinds join the backlog only once they are planned, which keeps the table
        /// to the objects Scrum works with.
        /// </remarks>
        /// <param name="db">The context; rows it adds are saved by the caller.</param>
        /// <param name="workspaceId">The owning workspace id.</param>
        /// <param name="sprintId">The sprint, or <see langword="null"/> for the backlog.</param>
        /// <param name="exceptObjectId">An object left out of the group, if any.</param>
        /// <returns>The members in rank order, unranked ones first, then by creation.</returns>
        private static List<(Guid ObjectId, ObjectPlanning Planning)> PlanningGroup(KleeneStarDbContext db, Guid workspaceId, Guid? sprintId, Guid? exceptObjectId = null)
        {
            var rows = (from o in db.Objects
                        where o.WorkspaceId == workspaceId && o.Id != exceptObjectId
                        join p in db.ObjectPlannings on o.Id equals p.ObjectId into plannings
                        from p in plannings.DefaultIfEmpty()
                        where p != null
                            ? p.SprintId == sprintId
                            : sprintId == null && o.Kind == ObjectKind.Issue
                        select new { o.Id, o.RawId, Planning = p })
                .ToList();

            var result = new List<(Guid ObjectId, ObjectPlanning Planning, int RawId)>(rows.Count);

            foreach (var row in rows)
            {
                var planning = row.Planning;

                if (planning is null)
                {
                    planning = new ObjectPlanning { ObjectId = row.Id };
                    db.ObjectPlannings.Add(planning);
                }

                result.Add((row.Id, planning, row.RawId));
            }

            return [.. result
                .OrderBy(x => x.Planning.Rank)
                .ThenBy(x => x.RawId)
                .Select(x => (x.ObjectId, x.Planning))];
        }
    }
}
