using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace KleeneStar.Model
{
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the approval policies of a workspace, or of every workspace.
        /// </summary>
        /// <param name="workspaceId">The workspace, or <see langword="null"/> for all.</param>
        /// <returns>The policies, ordered by name.</returns>
        public static IReadOnlyList<ApprovalPolicy> GetApprovalPolicies(Guid? workspaceId)
        {
            using var db = CreateDbContext();

            var policies = db.ApprovalPolicies.AsNoTracking();

            if (workspaceId is Guid id)
            {
                policies = policies.Where(x => x.WorkspaceId == id);
            }

            return [.. policies.OrderBy(x => x.Name)];
        }

        /// <summary>
        /// Returns an approval policy.
        /// </summary>
        /// <param name="policyId">The policy.</param>
        /// <returns>The policy, or <see langword="null"/>.</returns>
        public static ApprovalPolicy GetApprovalPolicy(Guid policyId)
        {
            using var db = CreateDbContext();

            return db.ApprovalPolicies.AsNoTracking().FirstOrDefault(x => x.Id == policyId);
        }

        /// <summary>
        /// Adds an approval policy.
        /// </summary>
        /// <param name="policy">The policy.</param>
        public static void AddApprovalPolicy(ApprovalPolicy policy)
        {
            ArgumentNullException.ThrowIfNull(policy);

            using var db = CreateDbContext();

            db.ApprovalPolicies.Add(policy);
            db.SaveChanges();
        }

        /// <summary>
        /// Writes the changes of an approval policy.
        /// </summary>
        /// <param name="policy">The policy carrying the new values.</param>
        public static void UpdateApprovalPolicy(ApprovalPolicy policy)
        {
            ArgumentNullException.ThrowIfNull(policy);

            using var db = CreateDbContext();

            var stored = db.ApprovalPolicies.FirstOrDefault(x => x.Id == policy.Id);

            if (stored is null)
            {
                return;
            }

            stored.ClassId = policy.ClassId;
            stored.Name = policy.Name;
            stored.Description = policy.Description;
            stored.Steps = policy.Steps;
            stored.State = policy.State;
            stored.AccessModifier = policy.AccessModifier;
            stored.AllowSelfApproval = policy.AllowSelfApproval;
            stored.DecisiveFieldIds = [.. policy.DecisiveFieldIds ?? []];
            stored.RequestStatusId = policy.RequestStatusId;
            stored.ApprovedStatusId = policy.ApprovedStatusId;
            stored.RejectedStatusId = policy.RejectedStatusId;
            stored.Updated = DateTime.UtcNow;

            db.SaveChanges();
        }

        /// <summary>
        /// Removes an approval policy; the approvals that followed it stay.
        /// </summary>
        /// <param name="policyId">The policy.</param>
        public static void RemoveApprovalPolicy(Guid policyId)
        {
            using var db = CreateDbContext();

            db.ApprovalPolicies.RemoveRange(db.ApprovalPolicies.Where(x => x.Id == policyId));
            db.SaveChanges();
        }

        /// <summary>
        /// Returns the approvals of an object with their decisions, the newest first.
        /// </summary>
        /// <param name="objectId">The object.</param>
        /// <returns>The approvals.</returns>
        public static IReadOnlyList<Approval> GetApprovals(Guid objectId)
        {
            using var db = CreateDbContext();

            return [.. db.Approvals
                .AsNoTracking()
                .Include(x => x.Decisions)
                .Where(x => x.ObjectId == objectId)
                .OrderByDescending(x => x.Requested)];
        }

        /// <summary>
        /// Returns the approvals in a state, with their decisions.
        /// </summary>
        /// <param name="state">The state.</param>
        /// <param name="limit">The most to return.</param>
        /// <returns>The approvals, the oldest first.</returns>
        public static IReadOnlyList<Approval> GetApprovals(ApprovalState state, int limit)
        {
            using var db = CreateDbContext();

            return [.. db.Approvals
                .AsNoTracking()
                .Include(x => x.Decisions)
                .Where(x => x.State == state)
                .OrderBy(x => x.Requested)
                .Take(limit)];
        }

        /// <summary>
        /// Returns the objects that have a pending approval, or whose latest approval ended in a
        /// state. A withdrawn approval says nothing about approved and rejected and is passed over
        /// there, unless it asked a policy again that had approved the object: see
        /// <see cref="Approved"/>.
        /// </summary>
        /// <param name="state">The state.</param>
        /// <param name="policy">The name of the policy the approvals follow, ignoring case, or
        /// <see langword="null"/> for every policy.</param>
        /// <returns>The ids of the objects, each once.</returns>
        public static HashSet<Guid> GetApprovalObjectIds(ApprovalState state, string policy = null)
        {
            using var db = CreateDbContext();

            IQueryable<Approval> approvals = db.Approvals;

            if (policy is not null)
            {
                // databases fold only some letters, so the spelling is matched here
                var names = db.Approvals.Select(x => x.PolicyName).Distinct().ToList()
                    .Where(x => string.Equals(x, policy, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                approvals = approvals.Where(x => names.Contains(x.PolicyName));
            }

            if (state == ApprovalState.Approved)
            {
                return [.. Approved(approvals).Select(x => x.ObjectId).Distinct()];
            }

            var matches = approvals.Where(x => x.State == state);

            if (state != ApprovalState.Pending)
            {
                var later = state == ApprovalState.Cancelled ? approvals : approvals.Where(x => x.State != ApprovalState.Cancelled);

                matches = matches.Where(x => !later.Any(y => y.ObjectId == x.ObjectId && y.Requested > x.Requested));
            }

            return [.. matches.Select(x => x.ObjectId).Distinct()];
        }

        /// <summary>
        /// Determines whether an object is approved.
        /// </summary>
        /// <param name="objectId">The object.</param>
        /// <returns><see langword="true"/> when its latest approval, withdrawn ones aside, is
        /// approved and no policy that had approved it was asked again since.</returns>
        public static bool IsApproved(Guid objectId)
        {
            using var db = CreateDbContext();

            return Approved(db.Approvals.Where(x => x.ObjectId == objectId)).Any();
        }

        /// <summary>
        /// Narrows approvals to those that make their object an approved one.
        /// </summary>
        /// <remarks>
        /// Asking a policy again takes its approval back, until it approves again. The new
        /// request may be pending, rejected or withdrawn: a requester who changed the amount
        /// after the approval would otherwise get the former approval back by withdrawing the
        /// request the change made, and the approval of another policy would cover for it.
        /// </remarks>
        /// <param name="approvals">The approvals to judge by.</param>
        /// <returns>The approvals that count.</returns>
        private static IQueryable<Approval> Approved(IQueryable<Approval> approvals)
        {
            return approvals
                .Where(x => x.State == ApprovalState.Approved)
                .Where(x => !approvals.Any(y => y.ObjectId == x.ObjectId && y.State != ApprovalState.Cancelled && y.Requested > x.Requested))
                .Where(x => !approvals.Any(y => y.ObjectId == x.ObjectId && y.State != ApprovalState.Approved
                    && approvals.Any(z => z.ObjectId == y.ObjectId && z.PolicyId == y.PolicyId && z.State == ApprovalState.Approved && z.Requested < y.Requested)
                    && !approvals.Any(z => z.ObjectId == y.ObjectId && z.PolicyId == y.PolicyId && z.State == ApprovalState.Approved && z.Requested > y.Requested)));
        }

        /// <summary>
        /// Returns an approval with its decisions.
        /// </summary>
        /// <param name="approvalId">The approval.</param>
        /// <returns>The approval, or <see langword="null"/>.</returns>
        public static Approval GetApproval(Guid approvalId)
        {
            using var db = CreateDbContext();

            return db.Approvals.AsNoTracking().Include(x => x.Decisions).FirstOrDefault(x => x.Id == approvalId);
        }

        /// <summary>
        /// Adds an approval.
        /// </summary>
        /// <param name="approval">The approval.</param>
        public static void AddApproval(Approval approval)
        {
            ArgumentNullException.ThrowIfNull(approval);

            using var db = CreateDbContext();

            db.Approvals.Add(approval);
            db.SaveChanges();
        }

        /// <summary>
        /// Writes the new state of an approval, and a decision with it, provided nobody changed
        /// the approval since it was read.
        /// </summary>
        /// <param name="approval">The approval carrying the new state and the version it was read at.</param>
        /// <param name="decision">The decision to record with it, or <see langword="null"/>.</param>
        /// <param name="objectVersion">
        /// The revision the object has to be at, compared in the same transaction, or
        /// <see langword="null"/> for any.
        /// </param>
        /// <returns><see langword="true"/> when written; <see langword="false"/> when somebody was
        /// faster, or the approver had already decided the step.</returns>
        /// <exception cref="ObjectVersionConflictException">
        /// The object is at another revision; nothing was written.
        /// </exception>
        public static bool UpdateApproval(Approval approval, ApprovalDecision decision, int? objectVersion = null)
        {
            ArgumentNullException.ThrowIfNull(approval);

            using var db = CreateDbContext();

            // comparison and write are one step: no commit joins the object's chain in between
            using var transaction = objectVersion.HasValue && db.Database.IsRelational() ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;

            if (objectVersion is int number)
            {
                var head = db.Commits.Where(x => x.ObjectId == approval.ObjectId).Max(x => (int?)x.Number) ?? 0;

                if (head != number)
                {
                    throw new ObjectVersionConflictException(approval.ObjectId, number, head);
                }
            }

            var stored = db.Approvals.FirstOrDefault(x => x.Id == approval.Id);

            if (stored is null || stored.Version != approval.Version)
            {
                return false;
            }

            stored.State = approval.State;
            stored.Steps = approval.Steps;
            stored.CurrentStep = approval.CurrentStep;
            stored.StepStarted = approval.StepStarted;
            stored.Completed = approval.Completed;
            stored.Outcome = approval.Outcome;
            stored.Version = Guid.NewGuid();

            if (decision is not null)
            {
                db.ApprovalDecisions.Add(decision);
            }

            try
            {
                db.SaveChanges();
                transaction?.Commit();
            }
            catch (DbUpdateException)
            {
                return false;
            }

            approval.Version = stored.Version;

            return true;
        }
    }
}
