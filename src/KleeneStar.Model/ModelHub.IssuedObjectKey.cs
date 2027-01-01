using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace KleeneStar.Model
{
    /// <summary>
    /// Gives out the keys of the objects (<see cref="IssuedObjectKey"/>).
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// How often another number is tried when a different process took the one before.
        /// </summary>
        private const int KeyAttempts = 100;

        private static readonly Lock _keyReservation = new();

        /// <summary>
        /// Gives out the next free key of a workspace and records it before it is returned, so
        /// that nobody else gets it.
        /// </summary>
        /// <remarks>
        /// The number follows the highest one ever given out: the keys of deleted objects and the
        /// former keys of moved ones are never given out again. Requests of this process take
        /// their turn; a second process on the same database is refused by the unique index and
        /// tries the number after. A key that is not used in the end leaves a gap.
        /// </remarks>
        /// <param name="prefix">The key of the workspace.</param>
        /// <returns>The key, for example <c>SD-18</c>.</returns>
        public static string ReserveObjectKey(string prefix)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(prefix);

            var start = prefix + "-";
            var number = 0;

            lock (_keyReservation)
            {
                for (var attempt = 1; ; attempt++)
                {
                    using var db = CreateDbContext();

                    number = Math.Max(number, HighestObjectNumber(db, start)) + 1;

                    var key = start + number.ToString(CultureInfo.InvariantCulture);

                    db.IssuedObjectKeys.Add(new IssuedObjectKey { Key = key, Created = DateTime.UtcNow });

                    try
                    {
                        db.SaveChanges();

                        return key;
                    }
                    catch (DbUpdateException) when (attempt < KeyAttempts)
                    {
                        // the number was taken in the same moment: the next one is tried
                    }
                }
            }
        }

        /// <summary>
        /// Returns the highest number in use behind the key of a workspace.
        /// </summary>
        /// <param name="db">The context to read through.</param>
        /// <param name="start">The key of the workspace with its hyphen.</param>
        /// <returns>The number, or zero.</returns>
        private static int HighestObjectNumber(KleeneStarDbContext db, string start)
        {
            var length = start.Length;
            var padded = start + "0";
            var keys = db.IssuedObjectKeys.Select(x => x.Key)
                .Concat(db.ObjectKeyAliases.Select(x => x.Key))
                .Concat(db.Objects.Select(x => x.Key))
                .Where(x => x.StartsWith(start));

            // the longer of two numbers without leading zeros is the higher one, so the database
            // finds it and one row is read instead of all
            var highest = keys
                .Where(x => !x.StartsWith(padded) && !x.Substring(length).Contains("-"))
                .OrderByDescending(x => x.Length)
                .ThenByDescending(x => x)
                .AsEnumerable()
                .Select(Number)
                .FirstOrDefault(x => x > 0);

            // keys with leading zeros come from other systems only
            return keys
                .Where(x => x.StartsWith(padded))
                .AsEnumerable()
                .Select(Number)
                .Append(highest)
                .Max();

            int Number(string key)
            {
                return int.TryParse(key.AsSpan(length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0;
            }
        }
    }
}
