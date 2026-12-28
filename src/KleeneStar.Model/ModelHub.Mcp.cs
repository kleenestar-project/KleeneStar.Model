using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// The confirmations of the MCP server.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Marks a confirmation as used, and forgets the expired ones.
        /// </summary>
        /// <param name="id">The confirmation.</param>
        /// <param name="expires">When it expires.</param>
        /// <param name="now">The current time.</param>
        /// <returns><see langword="true"/> for the first use, <see langword="false"/> for every other.</returns>
        public static bool TryUseMcpConfirmation(Guid id, DateTime expires, DateTime now)
        {
            using (var cleanup = CreateDbContext())
            {
                var expired = cleanup.McpConfirmations.Where(x => x.Expires < now).Take(100).ToList();

                if (expired.Count > 0)
                {
                    cleanup.McpConfirmations.RemoveRange(expired);

                    try
                    {
                        cleanup.SaveChanges();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        // another replica removed them first
                    }
                }
            }

            using var db = CreateDbContext();

            if (db.McpConfirmations.Any(x => x.Id == id))
            {
                return false;
            }

            db.McpConfirmations.Add(new McpConfirmation { Id = id, Expires = expires, Used = now });

            try
            {
                db.SaveChanges();

                return true;
            }
            catch (DbUpdateException) when (IsMcpConfirmationUsed(id))
            {
                return false;
            }
        }

        /// <summary>
        /// Determines whether a confirmation was used.
        /// </summary>
        /// <param name="id">The confirmation.</param>
        /// <returns><see langword="true"/> when it was.</returns>
        private static bool IsMcpConfirmationUsed(Guid id)
        {
            using var db = CreateDbContext();

            return db.McpConfirmations.Any(x => x.Id == id);
        }
    }
}
