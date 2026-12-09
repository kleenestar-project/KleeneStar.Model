using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with the KleeneStar.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the unpublished draft of the structure of a form.
        /// </summary>
        /// <param name="formId">The id of the form.</param>
        /// <returns>The draft, or <see langword="null"/> when the form has none.</returns>
        public static FormDraft GetFormDraft(Guid formId)
        {
            using var db = CreateDbContext();

            return db.FormDrafts
                .AsNoTracking()
                .FirstOrDefault(x => x.FormId == formId);
        }

        /// <summary>
        /// Stores the structure as the unpublished draft of a form, unless it was edited on top
        /// of another revision than the one stored.
        /// </summary>
        /// <remarks>
        /// The revision is compared here and guarded by the concurrency token of the row (and,
        /// for the first save, by the unique index on the form), so two saves presenting the
        /// same revision cannot both be stored, however close together they arrive.
        /// </remarks>
        /// <param name="formId">The id of the form.</param>
        /// <param name="content">The drafted structure (JSON).</param>
        /// <param name="expectedRevision">The revision the structure was edited on top of,
        /// <c>0</c> when no draft existed.</param>
        /// <param name="updaterId">The identity that wrote the change, or <c>null</c>.</param>
        /// <returns>The stored draft with its new revision, or <see langword="null"/> when the
        /// form does not exist or the revision is stale.</returns>
        public static FormDraft StoreFormDraft(Guid formId, string content, int expectedRevision, Guid? updaterId)
        {
            using var db = CreateDbContext();

            if (!db.Forms.AsNoTracking().Any(x => x.Id == formId))
            {
                return null;
            }

            var now = DateTime.UtcNow;
            var draft = db.FormDrafts.FirstOrDefault(x => x.FormId == formId);

            if ((draft?.Revision ?? 0) != expectedRevision)
            {
                return null;
            }

            if (draft is null)
            {
                draft = new FormDraft { FormId = formId, Created = now };
                db.FormDrafts.Add(draft);
            }

            draft.Content = content;
            draft.Revision = expectedRevision + 1;
            draft.Updated = now;
            draft.UpdaterId = updaterId;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // another save got there first: a concurrency conflict on an existing draft, or
                // the unique index on a draft opened by two saves at once
                return null;
            }

            return draft;
        }

        /// <summary>
        /// Discards the unpublished draft of a form. No-op when the form has none.
        /// </summary>
        /// <param name="formId">The id of the form.</param>
        /// <returns><see langword="true"/> when a draft existed and was removed.</returns>
        public static bool RemoveFormDraft(Guid formId)
        {
            using var db = CreateDbContext();

            var drafts = db.FormDrafts.Where(x => x.FormId == formId).ToList();

            db.FormDrafts.RemoveRange(drafts);
            db.SaveChanges();

            return drafts.Count > 0;
        }
    }
}
