using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides persistence for class-specific field presentation values.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Loads overrides for the requested inheritance chain.
        /// </summary>
        /// <param name="classIds">The classes in the inheritance chain.</param>
        /// <returns>The stored overrides.</returns>
        public static IReadOnlyList<FieldOverride> GetFieldOverrides(IEnumerable<Guid> classIds)
        {
            var ids = classIds.ToArray();
            using var db = CreateDbContext();
            return db.FieldOverrides.AsNoTracking().Where(x => ids.Contains(x.ClassId)).ToList();
        }

        /// <summary>
        /// Stores local overrides or removes the row when every property inherits.
        /// </summary>
        /// <param name="item">The local field settings.</param>
        public static void SaveFieldOverride(FieldOverride item)
        {
            using var db = CreateDbContext();
            var existing = db.FieldOverrides.SingleOrDefault(x => x.ClassId == item.ClassId && x.FieldId == item.FieldId);
            if (item.Label is null && item.Required is null && item.HelpText is null)
            {
                if (existing is not null) { db.FieldOverrides.Remove(existing); }
            }
            else if (existing is null)
            {
                db.FieldOverrides.Add(item);
            }
            else
            {
                item.Id = existing.Id;
                db.Entry(existing).CurrentValues.SetValues(item);
            }
            db.SaveChanges();
        }
    }
}
