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
        /// Returns the unpublished draft of a workflow.
        /// </summary>
        /// <param name="workflowId">The id of the workflow.</param>
        /// <returns>The draft, or <see langword="null"/> when the workflow has none.</returns>
        public static WorkflowDraft GetWorkflowDraft(Guid workflowId)
        {
            using var db = CreateDbContext();

            return db.WorkflowDrafts
                .AsNoTracking()
                .FirstOrDefault(x => x.WorkflowId == workflowId);
        }

        /// <summary>
        /// Stores the workflow as the unpublished draft, unless it was edited on top of another
        /// revision than the one stored.
        /// </summary>
        /// <remarks>
        /// The revision is compared here and guarded by the concurrency token of the row (and,
        /// for the first save, by the unique index on the workflow), so two saves presenting the
        /// same revision cannot both be stored, however close together they arrive.
        /// </remarks>
        /// <param name="workflowId">The id of the workflow.</param>
        /// <param name="content">The drafted workflow (JSON).</param>
        /// <param name="expectedRevision">The revision the workflow was edited on top of,
        /// <c>0</c> when no draft existed.</param>
        /// <param name="updaterId">The identity that wrote the change, or <c>null</c>.</param>
        /// <returns>The stored draft with its new revision, or <see langword="null"/> when the
        /// workflow does not exist or the revision is stale.</returns>
        public static WorkflowDraft StoreWorkflowDraft(Guid workflowId, string content, int expectedRevision, Guid? updaterId)
        {
            using var db = CreateDbContext();

            if (!db.Workflows.AsNoTracking().Any(x => x.Id == workflowId))
            {
                return null;
            }

            var now = DateTime.UtcNow;
            var draft = db.WorkflowDrafts.FirstOrDefault(x => x.WorkflowId == workflowId);

            if ((draft?.Revision ?? 0) != expectedRevision)
            {
                return null;
            }

            if (draft is null)
            {
                draft = new WorkflowDraft { WorkflowId = workflowId, Created = now };
                db.WorkflowDrafts.Add(draft);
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
        /// Discards the unpublished draft of a workflow. No-op when the workflow has none.
        /// </summary>
        /// <param name="workflowId">The id of the workflow.</param>
        /// <returns><see langword="true"/> when a draft existed and was removed.</returns>
        public static bool RemoveWorkflowDraft(Guid workflowId)
        {
            using var db = CreateDbContext();

            var drafts = db.WorkflowDrafts.Where(x => x.WorkflowId == workflowId).ToList();

            db.WorkflowDrafts.RemoveRange(drafts);
            db.SaveChanges();

            return drafts.Count > 0;
        }
    }
}
