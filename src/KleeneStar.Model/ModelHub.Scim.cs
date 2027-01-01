using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// What the identity providers know the accounts and groups by that they provision.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the links of a connection, those of deleted accounts included.
        /// </summary>
        /// <remarks>
        /// The source of an account decides which connection it belongs to, so the link of an
        /// account that signs in with another one by now is not answered.
        /// </remarks>
        /// <param name="connection">The connection.</param>
        /// <returns>The links.</returns>
        public static IReadOnlyList<ScimLink> GetScimLinks(string connection)
        {
            using var db = CreateDbContext();

            return [.. db.ScimLinks
                .AsNoTracking()
                .Where(x => x.Connection == connection && (x.IdentityId == null || x.Identity.AuthenticationSource == connection))];
        }

        /// <summary>
        /// Returns what the logins of all accounts are compared by, without loading the accounts.
        /// </summary>
        /// <returns>Id, user name, e-mail address and source of every account.</returns>
        public static IReadOnlyList<(Guid Id, string UserName, string Email, string Source)> GetIdentityLogins()
        {
            using var db = CreateDbContext();

            return [.. db.Identities
                .AsNoTracking()
                .Select(x => new { x.Id, x.UserName, x.Email, x.AuthenticationSource })
                .AsEnumerable()
                .Select(x => (x.Id, x.UserName, x.Email, x.AuthenticationSource))];
        }

        /// <summary>
        /// Returns the names of all groups, without loading the groups.
        /// </summary>
        /// <returns>Id and name of every group.</returns>
        public static IReadOnlyList<(Guid Id, string Name)> GetGroupNames()
        {
            using var db = CreateDbContext();

            return [.. db.Groups
                .AsNoTracking()
                .Select(x => new { x.Id, x.Name })
                .AsEnumerable()
                .Select(x => (x.Id, x.Name))];
        }

        /// <summary>
        /// Writes a link: the one of its account or group is changed, or a new one added.
        /// </summary>
        /// <param name="link">The link.</param>
        public static void SetScimLink(ScimLink link)
        {
            ArgumentNullException.ThrowIfNull(link);

            using var db = CreateDbContext();

            var stored = link.IdentityId is { } identityId
                ? db.ScimLinks.FirstOrDefault(x => x.IdentityId == identityId)
                : db.ScimLinks.FirstOrDefault(x => x.GroupId == link.GroupId);

            if (stored is null)
            {
                db.ScimLinks.Add(link);
            }
            else
            {
                stored.Connection = link.Connection;
                stored.ExternalId = link.ExternalId;
                stored.GivenName = link.GivenName;
                stored.FamilyName = link.FamilyName;
                stored.Created = link.Created;
                stored.Updated = link.Updated;
                stored.Deleted = link.Deleted;
            }

            db.SaveChanges();
        }
    }
}
