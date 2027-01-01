using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebIndex.Queries;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with groups.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns a materialized collection of groups, optionally filtered by a query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the returned groups.</param>
        /// <returns>A materialized enumeration of groups.</returns>
        public static IEnumerable<Group> GetGroups(IQuery<Group> query)
        {
            using var db = CreateDbContext();

            return [.. GetGroups(query, db)];
        }

        /// <summary>
        /// Returns a queryable collection of groups, optionally filtered by a query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the returned groups.</param>
        /// <param name="context">The database context used to execute the query.</param>
        /// <returns>An enumeration representing the filtered collection of groups.</returns>
        public static IEnumerable<Group> GetGroups(IQuery<Group> query, KleeneStarDbContext context)
        {
            var data = context.Groups
                .AsNoTracking()
                .Include(x => x.GroupPolicies)
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Identity);

            return query.Apply(data);
        }

        /// <summary>
        /// Returns the number of groups that satisfy the supplied query without
        /// materializing a single row. Counts against the bare group set, so neither the
        /// policies nor the memberships are dragged along. Callers must leave paging off
        /// the query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the counted groups.</param>
        /// <returns>The number of matching groups.</returns>
        public static int CountGroups(IQuery<Group> query)
        {
            using var db = CreateDbContext();

            return query.Apply(db.Groups.AsNoTracking()).Count();
        }

        /// <summary>
        /// Adds the specified group to the database if it does not already exist.
        /// </summary>
        /// <param name="group">The group to add.</param>
        public static void Add(Group group)
        {
            ArgumentNullException.ThrowIfNull(group);

            using var db = CreateDbContext();

            var query = new Query<Group>()
                .WhereEquals(x => x.Id, group.Id);

            if (query.Apply(db.Groups).Any())
            {
                return;
            }

            db.AddEntity(group);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates the specified group in the database.
        /// </summary>
        /// <param name="group">The group to update.</param>
        public static void Update(Group group)
        {
            ArgumentNullException.ThrowIfNull(group);

            using var db = CreateDbContext();

            db.UpdateEntity(group);
            db.SaveChanges();
        }

        /// <summary>
        /// Adds accounts to a group and takes others out of it. An account that is already a
        /// member, or none, is left out of the answer.
        /// </summary>
        /// <param name="groupId">The group.</param>
        /// <param name="add">The accounts to add.</param>
        /// <param name="remove">The accounts to take out.</param>
        /// <returns>The accounts whose membership changed.</returns>
        public static (IReadOnlyList<Identity> Added, IReadOnlyList<Identity> Removed) ChangeGroupMembers(Guid groupId, IReadOnlyCollection<Guid> add, IReadOnlyCollection<Guid> remove)
        {
            using var db = CreateDbContext();

            var group = db.Groups
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Identity)
                .FirstOrDefault(x => x.Id == groupId);

            if (group is null)
            {
                return ([], []);
            }

            var leaving = (remove ?? []).ToHashSet();
            var present = group.GroupMemberships.Select(x => x.Identity.Id).ToHashSet();
            var joining = (add ?? []).Where(x => !present.Contains(x) && !leaving.Contains(x)).Distinct().ToList();
            var gone = group.GroupMemberships.Where(x => leaving.Contains(x.Identity.Id)).ToList();
            var removed = gone.Select(x => x.Identity).ToList();
            var added = new List<Identity>();

            // in portions, because a database limits the parameters of a statement
            foreach (var portion in joining.Chunk(500))
            {
                added.AddRange(db.Identities.Where(x => portion.Contains(x.Id)));
            }

            if (added.Count == 0 && gone.Count == 0)
            {
                return ([], []);
            }

            db.RemoveRange(gone);
            db.AddRange(added.Select(x => new IdentityGroupMembership { IdentityId = x.RawId, GroupId = group.RawId }));
            db.SaveChanges();

            return (added, removed);
        }

        /// <summary>
        /// Removes the specified group from the database.
        /// </summary>
        /// <param name="group">The group to remove.</param>
        public static void Remove(Group group)
        {
            ArgumentNullException.ThrowIfNull(group);

            using var db = CreateDbContext();

            db.RemoveEntity(group);
            db.SaveChanges();
        }
    }
}