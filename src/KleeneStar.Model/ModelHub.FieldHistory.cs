using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ObjectEntity = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Model
{
    /// <summary>
    /// One recorded change of a field value: which object, which field, when, and from what to
    /// what - the row of a commit's change list flattened together with the commit's time.
    /// </summary>
    /// <param name="ObjectId">The object whose value changed.</param>
    /// <param name="FieldId">The field whose value changed.</param>
    /// <param name="Changed">When the commit carrying the change was recorded (UTC).</param>
    /// <param name="OldValue">The serialized value before, or null when the field had none.</param>
    /// <param name="NewValue">The serialized value after, or null when it was removed.</param>
    public sealed record FieldChange(Guid ObjectId, Guid FieldId, DateTime Changed, string OldValue, string NewValue);

    /// <summary>
    /// One recorded change of an attribute of an object, a class field or a system property,
    /// together with who made it and when.
    /// </summary>
    /// <param name="ObjectId">The object whose attribute changed.</param>
    /// <param name="FieldId">The class field, or null for a system property.</param>
    /// <param name="Initial">Whether the change belongs to the creation of the object.</param>
    /// <param name="Changed">When the commit carrying the change was recorded (UTC).</param>
    /// <param name="AuthorId">The account that made the change, or null for the system.</param>
    /// <param name="AuthorName">The name the account carried then.</param>
    /// <param name="OldValue">The serialized value before, or null when there was none.</param>
    /// <param name="NewValue">The serialized value after, or null when it was cleared.</param>
    public sealed record AttributeChange(Guid ObjectId, Guid? FieldId, bool Initial, DateTime Changed, Guid? AuthorId, string AuthorName, string OldValue, string NewValue);

    /// <summary>
    /// The value an object holds now for an attribute, with the time the object was created.
    /// </summary>
    /// <param name="ObjectId">The object.</param>
    /// <param name="FieldId">The class field, or null for a system property and for no value.</param>
    /// <param name="Created">When the object was created (UTC).</param>
    /// <param name="Value">The serialized value, or null when there is none.</param>
    public sealed record AttributeState(Guid ObjectId, Guid? FieldId, DateTime Created, string Value);

    /// <summary>
    /// Provides the bulk read of the value history the reports and the search for former values
    /// are computed from.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns every recorded change of the given fields, oldest first.
        /// </summary>
        /// <remarks>
        /// The reports ask "when did each of these objects enter which state", which is the
        /// history of one field per class - the workflow field. Reading it per object would be
        /// a query per object; reading it per field is one query for the whole set, and the
        /// caller narrows it to the objects it is about. The commit chain stays the authority:
        /// this is a projection of it, not a second record.
        /// </remarks>
        /// <param name="fieldIds">The fields whose changes are read. Cannot be null.</param>
        /// <returns>The changes, ordered by the time of their commit.</returns>
        public static IReadOnlyList<FieldChange> GetFieldChanges(IReadOnlyCollection<Guid> fieldIds)
        {
            ArgumentNullException.ThrowIfNull(fieldIds);

            if (fieldIds.Count == 0)
            {
                return [];
            }

            using var db = CreateDbContext();

            var ids = fieldIds.Distinct().ToList();

            return
            [
                .. db.Changes
                    .AsNoTracking()
                    .Where(x => x.FieldId != null && ids.Contains(x.FieldId.Value))
                    .Join
                    (
                        db.Commits.AsNoTracking(),
                        change => change.CommitId,
                        commit => commit.Id,
                        (change, commit) => new
                        {
                            commit.ObjectId,
                            FieldId = change.FieldId.Value,
                            commit.Created,
                            commit.Number,
                            change.Ordinal,
                            change.OldValue,
                            change.NewValue
                        }
                    )
                    .AsEnumerable()
                    .OrderBy(x => x.Created)
                    .ThenBy(x => x.Number)
                    .ThenBy(x => x.Ordinal)
                    .Select(x => new FieldChange(x.ObjectId, x.FieldId, x.Created, x.OldValue, x.NewValue))
            ];
        }

        /// <summary>
        /// Returns the recorded changes of one attribute across all objects, those of an object
        /// in the order of its chain.
        /// </summary>
        /// <param name="property">The name of a system property, or null for class fields.</param>
        /// <param name="fieldIds">The class fields; ignored for a system property.</param>
        /// <param name="values">
        /// The serialized values asked for, or null for any: only the objects that held one of
        /// them at some time are read, but with every change of the attribute, since a value is
        /// held until the next change.
        /// </param>
        /// <returns>The changes.</returns>
        public static IReadOnlyList<AttributeChange> GetAttributeChanges(string property, IReadOnlyCollection<Guid> fieldIds, IReadOnlyCollection<string> values = null)
        {
            using var db = CreateDbContext();

            var fields = (fieldIds ?? []).Distinct().ToList();
            var changes = property is not null
                ? db.Changes.AsNoTracking().Where(x => x.FieldId == null && x.Name == property)
                : db.Changes.AsNoTracking().Where(x => x.FieldId != null && fields.Contains(x.FieldId.Value));
            var rows = changes.Join(db.Commits.AsNoTracking(), x => x.CommitId, x => x.Id, (change, commit) => new { Change = change, Commit = commit });

            if (values is not null)
            {
                var wanted = values.Distinct().ToList();
                var holders = rows
                    .Where(x => wanted.Contains(x.Change.NewValue) || wanted.Contains(x.Change.OldValue))
                    .Select(x => x.Commit.ObjectId);

                rows = rows.Where(x => holders.Contains(x.Commit.ObjectId));
            }

            return
            [
                .. rows
                    .Select(x => new
                    {
                        x.Commit.ObjectId,
                        x.Commit.Number,
                        x.Commit.Type,
                        x.Commit.Created,
                        x.Commit.CreatedById,
                        x.Commit.CreatedByName,
                        x.Change.FieldId,
                        x.Change.Ordinal,
                        x.Change.OldValue,
                        x.Change.NewValue
                    })
                    .AsEnumerable()
                    .OrderBy(x => x.ObjectId)
                    .ThenBy(x => x.Number)
                    .ThenBy(x => x.Ordinal)
                    .Select(x => new AttributeChange(x.ObjectId, x.FieldId, x.Type == CommitType.Created, x.Created, x.CreatedById, x.CreatedByName, x.OldValue, x.NewValue))
            ];
        }

        /// <summary>
        /// Returns the ids of the objects a change of a system property is recorded for.
        /// </summary>
        /// <param name="property">The name of the property.</param>
        /// <returns>The ids.</returns>
        public static IReadOnlySet<Guid> GetRecordedObjectIds(string property)
        {
            using var db = CreateDbContext();

            return db.Changes.AsNoTracking()
                .Where(x => x.FieldId == null && x.Name == property)
                .Join(db.Commits.AsNoTracking(), x => x.CommitId, x => x.Id, (change, commit) => commit.ObjectId)
                .Distinct()
                .ToHashSet();
        }

        /// <summary>
        /// Returns the current values of class fields across all objects.
        /// </summary>
        /// <param name="fieldIds">The class fields.</param>
        /// <returns>The values, null where an object has none.</returns>
        public static IReadOnlyList<AttributeState> GetFieldStates(IReadOnlyCollection<Guid> fieldIds)
        {
            using var db = CreateDbContext();

            var fields = (fieldIds ?? []).Distinct().ToList();
            var states = db.Values.AsNoTracking()
                .Where(x => fields.Contains(x.FieldId) && x.Data != null && x.Data != "")
                .Join(db.Objects.AsNoTracking(), x => x.ObjectId, x => x.Id, (value, item) => new { item.Id, value.FieldId, item.Created, value.Data })
                .AsEnumerable()
                .Select(x => new AttributeState(x.Id, x.FieldId, x.Created, x.Data))
                .ToList();

            var present = states.Select(x => x.ObjectId).ToHashSet();

            states.AddRange(db.Objects.AsNoTracking()
                .Select(x => new { x.Id, x.Created })
                .AsEnumerable()
                .Where(x => !present.Contains(x.Id))
                .Select(x => new AttributeState(x.Id, null, x.Created, null)));

            return states;
        }

        /// <summary>
        /// Returns the current values of a column of the object row across all objects.
        /// </summary>
        /// <typeparam name="TValue">The type of the column.</typeparam>
        /// <param name="column">The column.</param>
        /// <param name="serialize">The form the history records its value in.</param>
        /// <returns>The values, null where an object has none.</returns>
        public static IReadOnlyList<AttributeState> GetPropertyStates<TValue>(Expression<Func<ObjectEntity, TValue>> column, Func<TValue, string> serialize)
        {
            ArgumentNullException.ThrowIfNull(column);
            ArgumentNullException.ThrowIfNull(serialize);

            using var db = CreateDbContext();

            // the column is read beside the id and the time, so only three columns travel
            var item = column.Parameters[0];
            var row = Expression.Lambda<Func<ObjectEntity, PropertyRow<TValue>>>
            (
                Expression.MemberInit
                (
                    Expression.New(typeof(PropertyRow<TValue>)),
                    Expression.Bind(typeof(PropertyRow<TValue>).GetProperty(nameof(PropertyRow<>.Id)), Expression.Property(item, nameof(ObjectEntity.Id))),
                    Expression.Bind(typeof(PropertyRow<TValue>).GetProperty(nameof(PropertyRow<>.Created)), Expression.Property(item, nameof(ObjectEntity.Created))),
                    Expression.Bind(typeof(PropertyRow<TValue>).GetProperty(nameof(PropertyRow<>.Value)), column.Body)
                ),
                item
            );

            return [.. db.Objects.AsNoTracking().Select(row).AsEnumerable().Select(x => new AttributeState(x.Id, null, x.Created, serialize(x.Value)))];
        }

        /// <summary>
        /// The columns read of an object row.
        /// </summary>
        /// <typeparam name="TValue">The type of the column.</typeparam>
        private sealed class PropertyRow<TValue>
        {
            /// <summary>
            /// Gets or sets the id of the object.
            /// </summary>
            public Guid Id { get; set; }

            /// <summary>
            /// Gets or sets when the object was created.
            /// </summary>
            public DateTime Created { get; set; }

            /// <summary>
            /// Gets or sets the value of the column.
            /// </summary>
            public TValue Value { get; set; }
        }
    }
}
