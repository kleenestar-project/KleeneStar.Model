using KleeneStar.Model.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KleeneStar.Model.Test
{
    /// <summary>
    /// Holds the tables of automation, integrations and approvals to their
    /// integrity on a real SQLite database - the in-memory provider of the other tests enforces
    /// neither foreign keys nor unique indexes: what belongs to an object goes with it, what
    /// belongs to a workspace goes with it, a record that must outlive its source does, and the
    /// indexes that keep a decision or a delivery single refuse a second one.
    /// </summary>
    public class UnitTestProcessIntegrity : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly Guid _workspaceId = Guid.NewGuid();
        private readonly Guid _classId = Guid.NewGuid();
        private readonly Guid _objectId = Guid.NewGuid();

        /// <summary>
        /// Opens a database with a workspace, a class and an object.
        /// </summary>
        public UnitTestProcessIntegrity()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            using var db = Context();

            db.Database.EnsureCreated();
            db.Workspaces.Add(new Workspace { Id = _workspaceId, Key = "INT", Name = "Integrity" });
            db.Classes.Add(new Class { Id = _classId, Name = "Ticket", WorkspaceId = _workspaceId });
            db.Objects.Add(new Entities.Object(_objectId) { Key = "INT-1", Summary = "First", WorkspaceId = _workspaceId, ClassId = _classId });
            db.SaveChanges();
        }

        /// <summary>
        /// Creates a context on the shared connection.
        /// </summary>
        /// <returns>The context.</returns>
        private KleeneStarDbContext Context()
        {
            return new KleeneStarDbContext(new DbContextOptionsBuilder<KleeneStarDbContext>().UseSqlite(_connection).Options);
        }

        /// <summary>
        /// Closes the database.
        /// </summary>
        public void Dispose()
        {
            _connection.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The approvals, decisions and planning of an object go with it.
        /// </summary>
        [Fact]
        public void ObjectDeletion_TakesItsRecordsAlong()
        {
            var approvalId = Guid.NewGuid();

            using (var db = Context())
            {
                db.Approvals.Add(new Approval { Id = approvalId, ObjectId = _objectId, PolicyId = Guid.NewGuid(), Steps = "[]", Requested = DateTime.UtcNow, StepStarted = DateTime.UtcNow, Version = Guid.NewGuid() });
                db.ApprovalDecisions.Add(new ApprovalDecision { Id = Guid.NewGuid(), ApprovalId = approvalId, IdentityId = Guid.NewGuid(), Decided = DateTime.UtcNow });
                db.ObjectPlannings.Add(new ObjectPlanning { ObjectId = _objectId, Rank = 1 });
                db.SaveChanges();
            }

            using (var db = Context())
            {
                db.Objects.Remove(db.Objects.Single(x => x.Id == _objectId));
                db.SaveChanges();
            }

            using var check = Context();

            Assert.Empty(check.Approvals);
            Assert.Empty(check.ApprovalDecisions);
            Assert.Empty(check.ObjectPlannings);
        }

        /// <summary>
        /// The rules, webhooks and approval policies of a workspace go with it.
        /// </summary>
        [Fact]
        public void WorkspaceDeletion_TakesItsConfigurationAlong()
        {

            using (var db = Context())
            {
                db.AutomationRules.Add(new AutomationRule { Id = Guid.NewGuid(), WorkspaceId = _workspaceId, Name = "r", Trigger = "object.created", Actions = "escalate", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.Webhooks.Add(new Webhook { Id = Guid.NewGuid(), WorkspaceId = _workspaceId, Name = "hook", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.ApprovalPolicies.Add(new ApprovalPolicy { Id = Guid.NewGuid(), WorkspaceId = _workspaceId, ClassId = _classId, Name = "p", Steps = "A: any x", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.SaveChanges();
            }

            using (var db = Context())
            {
                db.Workspaces.Remove(db.Workspaces.Single(x => x.Id == _workspaceId));
                db.SaveChanges();
            }

            using var check = Context();

            Assert.Empty(check.AutomationRules);
            Assert.Empty(check.Webhooks);
            Assert.Empty(check.ApprovalPolicies);
        }

        /// <summary>
        /// An approval outlives its policy and preserves the decision.
        /// </summary>
        [Fact]
        public void Approval_OutlivesItsPolicy()
        {
            var policyId = Guid.NewGuid();

            using (var db = Context())
            {
                db.ApprovalPolicies.Add(new ApprovalPolicy { Id = policyId, WorkspaceId = _workspaceId, ClassId = _classId, Name = "p", Steps = "A: any x", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.Approvals.Add(new Approval { Id = Guid.NewGuid(), ObjectId = _objectId, PolicyId = policyId, PolicyName = "p", Steps = "[]", Requested = DateTime.UtcNow, StepStarted = DateTime.UtcNow, Version = Guid.NewGuid() });
                db.SaveChanges();
            }

            using (var db = Context())
            {
                db.ApprovalPolicies.Remove(db.ApprovalPolicies.Single(x => x.Id == policyId));
                db.SaveChanges();
            }

            using var check = Context();

            Assert.Equal("p", Assert.Single(check.Approvals).PolicyName);
        }

        /// <summary>
        /// The indexes that keep things single refuse a second one: a decision per approver and
        /// step, a job per rule and occurrence, and a webhook name per
        /// workspace.
        /// </summary>
        [Fact]
        public void UniqueIndexes_RefuseDuplicates()
        {
            var approvalId = Guid.NewGuid();
            var approverId = Guid.NewGuid();
            var ruleId = Guid.NewGuid();

            using (var db = Context())
            {
                db.Approvals.Add(new Approval { Id = approvalId, ObjectId = _objectId, PolicyId = Guid.NewGuid(), Steps = "[]", Requested = DateTime.UtcNow, StepStarted = DateTime.UtcNow, Version = Guid.NewGuid() });
                db.AutomationRules.Add(new AutomationRule { Id = ruleId, WorkspaceId = _workspaceId, Name = "r", Trigger = "object.created", Actions = "escalate", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.SaveChanges();
            }

            void Refused(Action<KleeneStarDbContext> twice)
            {
                using (var db = Context())
                {
                    twice(db);
                    db.SaveChanges();
                }

                using var again = Context();

                twice(again);
                Assert.Throws<DbUpdateException>(() => again.SaveChanges());
            }

            Refused(db => db.ApprovalDecisions.Add(new ApprovalDecision { Id = Guid.NewGuid(), ApprovalId = approvalId, Step = 0, IdentityId = approverId, Decided = DateTime.UtcNow }));
            Refused(db => db.AutomationJobs.Add(new AutomationJob { Id = Guid.NewGuid(), RuleId = ruleId, ObjectId = _objectId, Trigger = "object.created", Deduplication = "same", Version = Guid.NewGuid(), Created = DateTime.UtcNow, Updated = DateTime.UtcNow, NextAttempt = DateTime.UtcNow }));
            Refused(db => db.Webhooks.Add(new Webhook { Id = Guid.NewGuid(), WorkspaceId = _workspaceId, Name = "same", Created = DateTime.UtcNow, Updated = DateTime.UtcNow }));
        }

        /// <summary>
        /// The path row of an object goes with it, the objects of a run go with the run, and a run
        /// key is unique (container phase 3).
        /// </summary>
        [Fact]
        public void ObjectPathAndOperation_CascadeAndUniqueness()
        {
            var operationId = Guid.NewGuid();

            using (var db = Context())
            {
                db.ObjectPaths.Add(new ObjectPath { ObjectId = _objectId, WorkspaceId = _workspaceId, Path = "/", Depth = 0 });
                db.ObjectOperations.Add(new ObjectOperation { Id = operationId, Key = "op-1", Kind = "archive", RootId = _objectId, WorkspaceId = _workspaceId, Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.ObjectOperationItems.Add(new ObjectOperationItem { OperationId = operationId, ObjectId = _objectId, Position = 0 });
                db.SaveChanges();
            }

            using (var db = Context())
            {
                db.ObjectOperations.Add(new ObjectOperation { Id = Guid.NewGuid(), Key = "op-1", Kind = "delete", RootId = _objectId, WorkspaceId = _workspaceId, Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                Assert.Throws<DbUpdateException>(() => db.SaveChanges());
            }

            using (var db = Context())
            {
                db.Objects.Remove(db.Objects.Single(x => x.Id == _objectId));
                db.ObjectOperations.Remove(db.ObjectOperations.Single(x => x.Id == operationId));
                db.SaveChanges();
            }

            using var check = Context();

            Assert.Empty(check.ObjectPaths);
            Assert.Empty(check.ObjectOperationItems);
        }

        /// <summary>
        /// The subtree range and the bulk rewrite of a moved subtree translate on SQLite and select
        /// exactly the prefix - the two query shapes the path index is built on.
        /// </summary>
        [Fact]
        public void ObjectPath_RangeAndRewriteTranslate()
        {
            var a = Guid.NewGuid().ToString("N");
            var b = Guid.NewGuid().ToString("N");
            var c = Guid.NewGuid().ToString("N");

            using (var db = Context())
            {
                db.ObjectPaths.Add(new ObjectPath { ObjectId = _objectId, WorkspaceId = _workspaceId, Path = $"/{a}/{b}/", Depth = 2 });
                db.SaveChanges();
            }

            var prefix = $"/{a}/";
            var upper = prefix[..^1] + "0";

            using (var db = Context())
            {
                Assert.Equal(1, db.ObjectPaths.Count(x => x.WorkspaceId == _workspaceId && x.Path.CompareTo(prefix) >= 0 && x.Path.CompareTo(upper) < 0));
                Assert.Equal(0, db.ObjectPaths.Count(x => x.WorkspaceId == _workspaceId && x.Path.CompareTo($"/{c}/") >= 0 && x.Path.CompareTo($"/{c}0") < 0));

                var newPrefix = $"/{c}/{a}/";
                var length = prefix.Length;

                Assert.Equal(1, db.ObjectPaths
                    .Where(x => x.Path.CompareTo(prefix) >= 0 && x.Path.CompareTo(upper) < 0)
                    .ExecuteUpdate(u => u
                        .SetProperty(x => x.Path, x => newPrefix + x.Path.Substring(length))
                        .SetProperty(x => x.Depth, x => x.Depth + 1)));
            }

            using var check = Context();
            var row = check.ObjectPaths.Single();

            Assert.Equal($"/{c}/{a}/{b}/", row.Path);
            Assert.Equal(3, row.Depth);
        }
    }
}
