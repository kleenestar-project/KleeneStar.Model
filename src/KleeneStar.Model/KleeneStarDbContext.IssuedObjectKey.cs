using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ObjectEntity = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Model
{
    /// <summary>
    /// Keeps the list of the object keys given out. Every object is written through the context,
    /// whoever creates it, so the keys are recorded here.
    /// </summary>
    public partial class KleeneStarDbContext
    {
        /// <summary>
        /// Gets or sets the object keys given out.
        /// </summary>
        public DbSet<IssuedObjectKey> IssuedObjectKeys { get; set; }

        /// <inheritdoc/>
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            RecordIssuedKeys();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        /// <inheritdoc/>
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            RecordIssuedKeys();

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>
        /// Records the keys of the objects that exist already, for a database from before keys
        /// were recorded. Does nothing once the list holds anything.
        /// </summary>
        public void RecordExistingObjectKeys()
        {
            if (IssuedObjectKeys.Any())
            {
                return;
            }

            Record(Objects.Select(x => x.Key).ToList().Concat(ObjectKeyAliases.Select(x => x.Key).ToList()));
            SaveChanges();
        }

        /// <summary>
        /// Records the keys of the objects about to be written.
        /// </summary>
        private void RecordIssuedKeys()
        {
            Record(ChangeTracker.Entries<ObjectEntity>()
                .Where(x => x.State == EntityState.Added
                    || (x.State == EntityState.Modified && x.Property(o => o.Key).IsModified))
                .Select(x => x.Entity.Key)
                .ToList());
        }

        /// <summary>
        /// Adds the keys the list does not hold yet.
        /// </summary>
        /// <param name="keys">The keys.</param>
        private void Record(IEnumerable<string> keys)
        {
            var wanted = keys.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();

            if (wanted.Count == 0)
            {
                return;
            }

            var known = IssuedObjectKeys.Local.Select(x => x.Key).ToHashSet();

            foreach (var chunk in wanted.Chunk(500))
            {
                known.UnionWith(IssuedObjectKeys.AsNoTracking().Where(x => chunk.Contains(x.Key)).Select(x => x.Key));
            }

            foreach (var key in wanted.Where(x => !known.Contains(x)))
            {
                IssuedObjectKeys.Add(new IssuedObjectKey { Key = key, Created = DateTime.UtcNow });
            }
        }
    }
}
