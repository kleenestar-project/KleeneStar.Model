using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebIndex.Queries;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with identities.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns a materialized collection of identities, optionally filtered by a query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the returned identities.</param>
        /// <returns>A materialized enumeration of identities.</returns>
        public static IEnumerable<Identity> GetIdentities(IQuery<Identity> query)
        {
            using var db = CreateDbContext();

            return [.. GetIdentities(query, db)];
        }

        /// <summary>
        /// Returns a queryable collection of identities, optionally filtered by a query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the returned identities.</param>
        /// <param name="context">The database context used to execute the query.</param>
        /// <returns>An enumeration representing the filtered collection of identities.</returns>
        public static IEnumerable<Identity> GetIdentities(IQuery<Identity> query, KleeneStarDbContext context)
        {
            var data = context.Identities
                .AsNoTracking()
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Group)
                        .ThenInclude(x => x.GroupPolicies);

            return query.Apply(data);
        }

        /// <summary>
        /// Returns the number of identities that satisfy the supplied query without
        /// materializing a single row. Counts against the bare identity set, so the group
        /// memberships are not dragged along. Callers must leave paging off the query.
        /// </summary>
        /// <param name="query">The query criteria used to filter the counted identities.</param>
        /// <returns>The number of matching identities.</returns>
        public static int CountIdentities(IQuery<Identity> query)
        {
            using var db = CreateDbContext();

            return query.Apply(db.Identities.AsNoTracking()).Count();
        }

        /// <summary>
        /// Adds the specified identity to the database if it does not already exist.
        /// </summary>
        /// <param name="identity">The identity to add.</param>
        public static void Add(Identity identity)
        {
            ArgumentNullException.ThrowIfNull(identity);

            using var db = CreateDbContext();

            var query = new Query<Identity>()
                .WhereEquals(x => x.Id, identity.Id);

            if (query.Apply(db.Identities).Any())
            {
                return;
            }

            db.AddEntity(identity);
            db.SaveChanges();
        }

        /// <summary>
        /// The columns an ordinary update never writes: the credentials and the link to an
        /// external account. They are written by <see cref="SetPasswordHash"/>,
        /// <see cref="CompletePasswordReset"/> and <see cref="SetExternalSubject"/> alone, and
        /// the revocation mark by the change of the state itself.
        /// </summary>
        private static readonly string[] _credentialColumns =
        [
            nameof(Identity.PasswordHash),
            nameof(Identity.PasswordChanged),
            nameof(Identity.PasswordChangeRequired),
            nameof(Identity.ExternalSubject),
            nameof(Identity.CredentialsRevoked)
        ];

        /// <summary>
        /// Updates the specified identity in the database, leaving its credentials alone.
        /// </summary>
        /// <remarks>
        /// Every identity that has been out to a client comes back with its password hash
        /// blanked - the REST serializer ships every public property, so the endpoints strip
        /// it - and the whole-row update would write that blank back. So the credential columns
        /// keep their stored values whatever the incoming copy says.
        /// <para>
        /// An account that stops being active has its credentials voided in the same save
        /// (<see cref="Identity.CredentialsRevoked"/>), so there is no moment in which it is
        /// disabled and its sign-ins would outlast that. An account that was already inactive
        /// before the mark existed gets it when it is activated again.
        /// </para>
        /// <para>
        /// An account that moves to another authentication source loses its link to the identity
        /// provider of the former one (<see cref="ScimLink"/>) in the same save, so that provider
        /// neither finds it again nor counts it as one it deleted, also after a move back.
        /// </para>
        /// </remarks>
        /// <param name="identity">The identity to update.</param>
        /// <returns><see langword="true"/> when the account stopped being active.</returns>
        public static bool Update(Identity identity)
        {
            ArgumentNullException.ThrowIfNull(identity);

            using var db = CreateDbContext();

            db.UpdateEntity(identity);

            var tracked = db.ChangeTracker.Entries<Identity>()
                .FirstOrDefault(x => x.Entity.RawId == identity.RawId);
            var deactivated = false;

            if (tracked is not null)
            {
                foreach (var column in _credentialColumns)
                {
                    var property = tracked.Property(column);

                    property.CurrentValue = property.OriginalValue;
                    property.IsModified = false;
                }

                var state = tracked.Property(x => x.State);
                var revoked = tracked.Property(x => x.CredentialsRevoked);

                deactivated = state.OriginalValue == IdentityState.Active && state.CurrentValue != IdentityState.Active;

                if (deactivated || (state.OriginalValue != IdentityState.Active && state.CurrentValue == IdentityState.Active && revoked.OriginalValue is null))
                {
                    revoked.CurrentValue = DateTime.UtcNow;
                }

                var source = tracked.Property(x => x.AuthenticationSource);

                if (!IdentitySource.AreEqual(source.OriginalValue, source.CurrentValue))
                {
                    db.ScimLinks.RemoveRange(db.ScimLinks.Where(x => x.IdentityId == identity.Id));
                }
            }

            db.SaveChanges();

            return deactivated;
        }

        /// <summary>
        /// Removes the specified identity from the database.
        /// </summary>
        /// <param name="identity">The identity to remove.</param>
        public static void Remove(Identity identity)
        {
            ArgumentNullException.ThrowIfNull(identity);

            using var db = CreateDbContext();

            db.RemoveEntity(identity);
            db.SaveChanges();
        }
    }
}