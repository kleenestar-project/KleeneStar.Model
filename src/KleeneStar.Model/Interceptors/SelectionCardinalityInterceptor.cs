using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KleeneStar.Model.Interceptors
{
    /// <summary>
    /// Normalizes legacy multiple-selection fields written by old clients, imports and templates.
    /// </summary>
    internal sealed class SelectionCardinalityInterceptor : SaveChangesInterceptor
    {
        private const int LegacyMultipleSelection = 29;

        /// <summary>
        /// Gets the shared interceptor for field saves.
        /// </summary>
        internal static SelectionCardinalityInterceptor Instance { get; } = new();

        /// <summary>
        /// Normalizes tracked fields before a synchronous save.
        /// </summary>
        /// <param name="eventData">The data for the pending save.</param>
        /// <param name="result">The current interception result.</param>
        /// <returns>The unchanged interception result.</returns>
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            NormalizeFields(eventData.Context);
            return result;
        }

        /// <summary>
        /// Normalizes tracked fields before an asynchronous save.
        /// </summary>
        /// <param name="eventData">The data for the pending save.</param>
        /// <param name="result">The current interception result.</param>
        /// <param name="cancellationToken">The token that cancels the save.</param>
        /// <returns>The unchanged interception result.</returns>
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            NormalizeFields(eventData.Context);
            return ValueTask.FromResult(result);
        }

        /// <summary>
        /// Keeps the original multiplicity when converting a legacy field to Selection.
        /// </summary>
        /// <param name="context">The context that is saving the fields.</param>
        private static void NormalizeFields(DbContext context)
        {
            if (context is null)
            {
                return;
            }

            foreach (var entry in context.ChangeTracker.Entries<Field>()
                .Where(entry => (entry.State is EntityState.Added or EntityState.Modified)
                    && (int)entry.Entity.FieldType == LegacyMultipleSelection))
            {
                entry.Property(field => field.FieldType).CurrentValue = FieldType.Selection;
                entry.Property(field => field.Cardinality).CurrentValue = FieldCardinality.Multiple;
                if (entry.Entity.CardinalityMax <= 1)
                {
                    entry.Property(field => field.CardinalityUnlimited).CurrentValue = true;
                }
            }
        }
    }
}
