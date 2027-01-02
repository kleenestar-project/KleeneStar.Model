using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides the persistence of the imports of the workspaces.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the imports of a workspace, by name.
        /// </summary>
        /// <param name="workspaceId">The workspace.</param>
        /// <returns>The imports.</returns>
        public static IReadOnlyList<ImportDefinition> GetImportDefinitions(Guid workspaceId)
        {
            using var db = CreateDbContext();

            return [.. db.ImportDefinitions.AsNoTracking().Where(x => x.WorkspaceId == workspaceId).OrderBy(x => x.Name)];
        }

        /// <summary>
        /// Returns an import.
        /// </summary>
        /// <param name="id">The import.</param>
        /// <returns>The import, or null.</returns>
        public static ImportDefinition GetImportDefinition(Guid id)
        {
            using var db = CreateDbContext();

            return db.ImportDefinitions.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// Returns the imports whose schedule is due.
        /// </summary>
        /// <param name="now">The current time (UTC).</param>
        /// <returns>The ids of the due imports.</returns>
        public static IReadOnlyList<Guid> GetDueImportIds(DateTime now)
        {
            using var db = CreateDbContext();

            return [.. db.ImportDefinitions
                .Where(x => x.Enabled && x.NextRun != null && x.NextRun <= now && (x.LockedUntil == null || x.LockedUntil < now))
                .OrderBy(x => x.NextRun)
                .Select(x => x.Id)];
        }

        /// <summary>
        /// Adds an import.
        /// </summary>
        /// <param name="definition">The import.</param>
        public static void Add(ImportDefinition definition)
        {
            using var db = CreateDbContext();

            definition.Workspace = null;
            definition.Class = null;
            definition.Creator = null;
            db.ImportDefinitions.Add(definition);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates an import. The lock of a running import is left as it is.
        /// </summary>
        /// <param name="definition">The import.</param>
        public static void Update(ImportDefinition definition)
        {
            using var db = CreateDbContext();

            var stored = db.ImportDefinitions.FirstOrDefault(x => x.Id == definition.Id);

            if (stored is null)
            {
                return;
            }

            definition.RawId = stored.RawId;
            definition.LockedUntil = stored.LockedUntil;
            db.Entry(stored).CurrentValues.SetValues(definition);
            db.SaveChanges();
        }

        /// <summary>
        /// Removes an import with its runs and links.
        /// </summary>
        /// <param name="definition">The import.</param>
        public static void Remove(ImportDefinition definition)
        {
            using var db = CreateDbContext();

            var stored = db.ImportDefinitions.FirstOrDefault(x => x.Id == definition.Id);

            if (stored is not null)
            {
                db.ImportDefinitions.Remove(stored);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Takes the lock of an import, so that only one run - of all replicas - holds it.
        /// </summary>
        /// <param name="id">The import.</param>
        /// <param name="now">The current time (UTC).</param>
        /// <param name="until">Until when the lock holds.</param>
        /// <returns>True when the caller holds the lock.</returns>
        public static bool TryLockImport(Guid id, DateTime now, DateTime until)
        {
            using var db = CreateDbContext();

            return db.ImportDefinitions
                .Where(x => x.Id == id && (x.LockedUntil == null || x.LockedUntil < now))
                .ExecuteUpdate(x => x.SetProperty(d => d.LockedUntil, until)) == 1;
        }

        /// <summary>
        /// Prolongs or releases the lock of an import and sets its next run.
        /// </summary>
        /// <param name="id">The import.</param>
        /// <param name="until">Until when the lock holds, or null to release it.</param>
        public static void SetImportLock(Guid id, DateTime? until)
        {
            using var db = CreateDbContext();

            db.ImportDefinitions.Where(x => x.Id == id).ExecuteUpdate(x => x.SetProperty(d => d.LockedUntil, until));
        }

        /// <summary>
        /// Sets when an import is due next.
        /// </summary>
        /// <param name="id">The import.</param>
        /// <param name="nextRun">The next run (UTC), or null.</param>
        public static void SetImportNextRun(Guid id, DateTime? nextRun)
        {
            using var db = CreateDbContext();

            db.ImportDefinitions.Where(x => x.Id == id).ExecuteUpdate(x => x.SetProperty(d => d.NextRun, nextRun));
        }

        /// <summary>
        /// Checks whether another object carries a value in a field.
        /// </summary>
        /// <param name="fieldId">The field.</param>
        /// <param name="spellings">The value in every form it may be stored in.</param>
        /// <param name="exceptObjectId">The object that may carry it.</param>
        /// <returns>True when it is taken.</returns>
        public static bool IsValueTaken(Guid fieldId, IReadOnlyCollection<string> spellings, Guid exceptObjectId)
        {
            using var db = CreateDbContext();

            return db.Values.Any(x => x.FieldId == fieldId && spellings.Contains(x.Data) && x.ObjectId != exceptObjectId);
        }

        /// <summary>
        /// Returns the values other objects carry in a field that contain a fragment, for a
        /// comparison the database cannot make.
        /// </summary>
        /// <param name="fieldId">The field.</param>
        /// <param name="fragment">The fragment.</param>
        /// <param name="exponents">Whether numbers written with an exponent are returned as well.</param>
        /// <param name="exceptObjectId">The object left out.</param>
        /// <returns>The values.</returns>
        public static IReadOnlyList<string> GetValueData(Guid fieldId, string fragment, bool exponents, Guid exceptObjectId)
        {
            using var db = CreateDbContext();

            return [.. db.Values
                .Where(x => x.FieldId == fieldId && x.ObjectId != exceptObjectId && x.Data != null)
                .Where(x => x.Data.Contains(fragment) || (exponents && (x.Data.Contains("e") || x.Data.Contains("E"))))
                .Select(x => x.Data)];
        }

        /// <summary>
        /// Returns the latest runs of an import, newest first.
        /// </summary>
        /// <param name="definitionId">The import.</param>
        /// <param name="count">How many.</param>
        /// <returns>The runs.</returns>
        public static IReadOnlyList<ImportRun> GetImportRuns(Guid definitionId, int count)
        {
            using var db = CreateDbContext();

            return [.. db.ImportRuns.AsNoTracking().Where(x => x.DefinitionId == definitionId).OrderByDescending(x => x.Started).ThenByDescending(x => x.RawId).Take(count)];
        }

        /// <summary>
        /// Adds or updates a run and drops the oldest ones beyond the number to keep.
        /// </summary>
        /// <param name="run">The run.</param>
        /// <param name="keep">How many runs of the import are kept.</param>
        public static void Save(ImportRun run, int keep = 50)
        {
            using var db = CreateDbContext();

            run.Definition = null;

            if (run.RawId == 0)
            {
                db.ImportRuns.Add(run);
            }
            else
            {
                db.ImportRuns.Update(run);
            }

            db.SaveChanges();

            var old = db.ImportRuns
                .Where(x => x.DefinitionId == run.DefinitionId)
                .OrderByDescending(x => x.Started)
                .ThenByDescending(x => x.RawId)
                .Skip(keep)
                .ToList();

            if (old.Count > 0)
            {
                db.ImportRuns.RemoveRange(old);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Returns the links of an import, row key to object.
        /// </summary>
        /// <param name="definitionId">The import.</param>
        /// <returns>The object ids by external key.</returns>
        public static Dictionary<string, Guid> GetImportLinks(Guid definitionId)
        {
            using var db = CreateDbContext();

            return db.ImportLinks.AsNoTracking()
                .Where(x => x.DefinitionId == definitionId)
                .ToDictionary(x => x.ExternalKey, x => x.ObjectId, StringComparer.Ordinal);
        }

        /// <summary>
        /// Remembers the object a row became.
        /// </summary>
        /// <param name="link">The link.</param>
        public static void Add(ImportLink link)
        {
            using var db = CreateDbContext();

            link.Definition = null;
            link.Object = null;

            var stored = db.ImportLinks.FirstOrDefault(x => x.DefinitionId == link.DefinitionId && x.ExternalKey == link.ExternalKey);

            if (stored is null)
            {
                db.ImportLinks.Add(link);
            }
            else
            {
                stored.ObjectId = link.ObjectId;
            }

            db.SaveChanges();
        }
    }
}
