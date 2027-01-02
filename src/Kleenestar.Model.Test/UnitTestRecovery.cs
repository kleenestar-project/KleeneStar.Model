using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace KleeneStar.Model.Test
{
    /// <summary>
    /// Tests what recovery rests on: the migrations build a database from nothing that matches
    /// the model, a backup is a consistent and checked copy that holds the data, and a backup
    /// never overwrites another.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestRecovery : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "kleenestar-recovery-" + Guid.NewGuid().ToString("N"));
        private readonly DatabaseSettings _previous = ModelHub.DatabaseSettings;

        /// <summary>
        /// Points the model hub at a fresh SQLite file.
        /// </summary>
        public UnitTestRecovery()
        {
            Directory.CreateDirectory(_directory);

            ModelHub.DatabaseSettings = new DatabaseSettings
            {
                Provider = "Microsoft.Data.Sqlite",
                Assembly = "KleeneStar.Model.Sqlite",
                ConnectionString = $"Data Source={Path.Combine(_directory, "kleenestar.db")};Pooling=False"
            };
        }

        /// <summary>
        /// Restores the settings and removes the files.
        /// </summary>
        public void Dispose()
        {
            ModelHub.DatabaseSettings = _previous;

            try
            {
                Directory.Delete(_directory, recursive: true);
            }
            catch (IOException)
            {
                // a file still held by the sqlite runtime is left to the temp folder's cleanup
            }

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Every migration applies to an empty database, and the result is the model: nothing
        /// in the entities or their configuration is left without a migration.
        /// </summary>
        [Fact]
        public void Migrations_BuildTheModelFromNothing()
        {
            using var db = ModelHub.CreateDbContext();

            db.Database.Migrate();

            Assert.Empty(db.Database.GetPendingMigrations());
            Assert.False(db.Database.HasPendingModelChanges(), "The model has changes no migration carries.");
        }

        /// <summary>
        /// The initial migration is the baseline the databases of the beta phase are carried
        /// from: it stays, and every change of the model is a migration of its own after it.
        /// </summary>
        [Fact]
        public void Migrations_StartAtTheBetaBaseline()
        {
            using var db = ModelHub.CreateDbContext();

            Assert.Equal("20270102083415_InitialCreate", db.Database.GetMigrations().First());
        }

        /// <summary>
        /// The responsibilities reach a database with organizations: these stay and name nobody
        /// yet, and of the settings only the employee directory goes, whose place they take.
        /// </summary>
        [Fact]
        public void Migrations_KeepOrganizationsAndRemoveTheEmployeeDirectory()
        {
            using var db = ModelHub.CreateDbContext();
            var (organizationId, memberId) = (Guid.NewGuid(), Guid.NewGuid());

            db.GetService<IMigrator>().Migrate("20270102083415_InitialCreate");
            db.Database.ExecuteSql($"""INSERT INTO "Organization" ("Guid", "Name", "Tenants", "Groups", "Identities", "Created", "Updated") VALUES ({organizationId}, 'Sales', '[]', '[]', {$"[\"{memberId}\"]"}, {DateTime.UtcNow}, {DateTime.UtcNow})""");

            foreach (var (plugin, name) in new[] { ("kleenestar.core", "employees"), ("kleenestar.core", "other"), ("kleenestar.inventory", "employees") })
            {
                db.Database.ExecuteSql($"""INSERT INTO "PluginSetting" ("Guid", "Plugin", "Name", "Value", "Created", "Updated") VALUES ({Guid.NewGuid()}, {plugin}, {name}, {"{}"}, {DateTime.UtcNow}, {DateTime.UtcNow})""");
            }

            db.Database.Migrate();

            var stored = Assert.Single(db.Organizations.AsNoTracking());

            Assert.Equal((organizationId, "Sales"), (stored.Id, stored.Name));
            Assert.Equal([memberId], stored.IdentityIds);
            Assert.Empty(stored.Responsibilities);
            Assert.Empty(stored.Codes);
            Assert.Equal([("kleenestar.core", "other"), ("kleenestar.inventory", "employees")], db.PluginSettings.AsNoTracking().OrderBy(x => x.PluginId).Select(x => ValueTuple.Create(x.PluginId, x.Name)));

            // and what is entered afterwards is kept, also when it is changed
            stored.Codes = ["4711"];
            stored.Responsibilities = [new OrganizationResponsibility { Function = OrganizationResponsibility.Head, IdentityIds = [memberId] }];
            ModelHub.Update(stored);
            stored.Responsibilities[0].GroupIds.Add(organizationId);
            ModelHub.Update(stored);

            var changed = Assert.Single(ModelHub.GetOrganizations());

            Assert.Equal(["4711"], changed.Codes);
            Assert.Equal((memberId, organizationId), (changed.Responsibilities[0].IdentityIds[0], changed.Responsibilities[0].GroupIds[0]));
        }

        /// <summary>
        /// Persists allowed children on creation and supports replacing or clearing the selection.
        /// </summary>
        [Fact]
        public void AllowedChildSelectionsPersist()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.Database.Migrate();
            var workspace = new Workspace { Key = "CHILDREN", Name = "Children" };
            var first = new Class { WorkspaceId = workspace.Id, Name = "First" };
            var second = new Class { WorkspaceId = workspace.Id, Name = "Second" };
            db.Workspaces.Add(workspace);
            db.Classes.AddRange(first, second);
            db.SaveChanges();
            var parent = new Class { WorkspaceId = workspace.Id, Name = "Parent", AllowedChildren = [first] };

            // act
            ModelHub.Add(parent);
            var initial = db.Classes.AsNoTracking().Include(x => x.AllowedChildren).Single(x => x.Id == parent.Id);
            var initialIds = initial.AllowedChildIds;
            initial.AllowedChildren = [second];
            ModelHub.Update(initial, updateAllowedChildren: true);
            var replaced = db.Classes.AsNoTracking().Include(x => x.AllowedChildren).Single(x => x.Id == parent.Id);
            var replacedIds = replaced.AllowedChildIds;
            replaced.AllowedChildren = [];
            ModelHub.Update(replaced);
            var preserved = db.Classes.AsNoTracking().Include(x => x.AllowedChildren).Single(x => x.Id == parent.Id);
            ModelHub.Update(replaced, updateAllowedChildren: true);
            var cleared = db.Classes.AsNoTracking().Include(x => x.AllowedChildren).Single(x => x.Id == parent.Id);

            // validation
            Assert.Equal(first.Id, Assert.Single(initialIds));
            Assert.Equal(second.Id, Assert.Single(replacedIds));
            Assert.Equal(second.Id, Assert.Single(preserved.AllowedChildIds));
            Assert.Empty(cleared.AllowedChildIds);
        }

        /// <summary>
        /// Verifies that the current schema stores field options without the former planning and catalog
        /// tables. The name ObjectPlanning is taken again by the Scrum planning of objects.
        /// </summary>
        [Fact]
        public void Migrations_PersistFieldOptionsWithoutPlanningAndCatalogs()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.Database.Migrate();
            var workspace = new Workspace { Key = "OPTIONS", Name = "Field options" };
            var owner = new Class { WorkspaceId = workspace.Id, Name = "Device" };
            var field = new Field { ClassId = owner.Id, Name = "Location", FieldType = FieldType.Selection, Options = ["Berlin"] };
            db.Workspaces.Add(workspace);
            db.Classes.Add(owner);
            db.Fields.Add(field);
            // act
            db.SaveChanges();
            db.ChangeTracker.Clear();

            // validation
            Assert.Equal(workspace.Id, db.Workspaces.Single().Id);
            Assert.Equal("Berlin", Assert.Single(db.Fields.Single().Options));
            Assert.Empty(db.Database.SqlQueryRaw<string>("""
                SELECT name AS Value FROM sqlite_master WHERE type = 'table' AND name IN
                ('FieldCatalogBinding', 'IdentityCapacity', 'ValueCatalogVersion',
                 'Worklog', 'WorkspacePlanning', 'Milestone', 'ValueCatalog')
                """).ToList());
        }

        /// <summary>
        /// Persists explicit inherited field settings on the migrated schema without changing the base field.
        /// </summary>
        [Fact]
        public void InheritedFieldSettingsPreserveExplicitValues()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.Database.Migrate();
            var workspace = new Workspace { Key = "INHERIT", Name = "Inheritance" };
            var parent = new Class { WorkspaceId = workspace.Id, Name = "Base" };
            var child = new Class { WorkspaceId = workspace.Id, Name = "Derived", InheritedId = parent.Id };
            var field = new Field { ClassId = parent.Id, Name = "Serial" };
            var settings = new FieldOverride
            {
                ClassId = child.Id,
                FieldId = field.Id,
                Label = "Device serial",
                Required = false,
                HelpText = ""
            };
            db.Workspaces.Add(workspace);
            db.Classes.AddRange(parent, child);
            db.Fields.Add(field);

            // act
            db.FieldOverrides.Add(settings);
            db.SaveChanges();
            db.ChangeTracker.Clear();

            // validation
            var local = Assert.Single(db.FieldOverrides);
            Assert.Equal(child.Id, local.ClassId);
            Assert.Equal(field.Id, local.FieldId);
            Assert.Equal("Device serial", local.Label);
            Assert.False(local.Required);
            Assert.Equal("", local.HelpText);
            Assert.Equal("Serial", db.Fields.Single().Name);
        }

        /// <summary>
        /// Persists a changed field type and normalizes only the former multiple selection type.
        /// </summary>
        /// <param name="submittedType">The field type supplied by the caller.</param>
        /// <param name="expectedType">The field type expected after the update.</param>
        /// <param name="expectedCardinality">The expected cardinality after the update.</param>
        [Theory]
        [InlineData(FieldType.Reference, FieldType.Reference, FieldCardinality.Single)]
        [InlineData(FieldType.Selection, FieldType.Selection, FieldCardinality.Single)]
        [InlineData((FieldType)29, FieldType.Selection, FieldCardinality.Multiple)]
        public void FieldTypeChangesPersist(FieldType submittedType, FieldType expectedType, FieldCardinality expectedCardinality)
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.Database.Migrate();
            var workspace = new Workspace { Key = "TYPE", Name = "Field types" };
            var owner = new Class { WorkspaceId = workspace.Id, Name = "Device" };
            var field = new Field { ClassId = owner.Id, Name = "Manufacturer", FieldType = FieldType.Text };
            db.Workspaces.Add(workspace);
            db.Classes.Add(owner);
            db.Fields.Add(field);
            db.SaveChanges();
            db.ChangeTracker.Clear();

            // act
            field.FieldType = submittedType;
            ModelHub.Update(field);

            // validation
            var stored = Assert.Single(db.Fields);
            Assert.Equal(expectedType, stored.FieldType);
            Assert.Equal(expectedCardinality, stored.Cardinality);
            Assert.Equal(expectedCardinality == FieldCardinality.Multiple, stored.CardinalityUnlimited);
        }

        /// <summary>
        /// A backup holds the data as it was, passes the integrity check, and is never written
        /// over an existing one.
        /// </summary>
        [Fact]
        public void Backup_IsAConsistentCheckedCopy()
        {
            using (var db = ModelHub.CreateDbContext())
            {
                db.Database.Migrate();
                db.Workspaces.Add(new Workspace { Id = Guid.NewGuid(), Key = "BAK", Name = "Backed up" });
                db.SaveChanges();
            }

            var file = Path.Combine(_directory, "backup", "kleenestar-1.db");

            ModelHub.Backup(file);

            Assert.Equal("ok", ModelHub.CheckIntegrity(file));
            Assert.Throws<IOException>(() => ModelHub.Backup(file));

            // the copy, opened on its own, holds what the database held
            var original = ModelHub.DatabaseSettings;

            ModelHub.DatabaseSettings = new DatabaseSettings { Provider = original.Provider, Assembly = original.Assembly, ConnectionString = $"Data Source={file};Pooling=False" };

            try
            {
                using var copy = ModelHub.CreateDbContext();

                Assert.Equal("BAK", Assert.Single(copy.Workspaces).Key);
            }
            finally
            {
                ModelHub.DatabaseSettings = original;
            }
        }

        /// <summary>
        /// A database the installation does not back up itself is refused with the reason.
        /// </summary>
        [Fact]
        public void Backup_RefusesOtherProviders()
        {
            ModelHub.DatabaseSettings = new DatabaseSettings { Provider = "Npgsql", ConnectionString = "Host=none" };

            Assert.Throws<NotSupportedException>(() => ModelHub.Backup(Path.Combine(_directory, "x.db")));
        }

        /// <summary>
        /// Verifies that category cleanup respects both relationships in the SQLite database.
        /// </summary>
        [Fact]
        public void CategoryCleanupPreservesInsightReferences()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.Database.Migrate();
            var shared = new Category { Name = "Shared" };
            var workspace = new Workspace
            {
                Key = "WS",
                Name = "Workspace",
                Categories = [shared, new Category { Name = "Workspace only" }]
            };
            var insight = new Insight
            {
                Name = "Summary",
                State = InsightState.Deleted,
                Categories = [shared, new Category { Name = "Insight only" }]
            };
            db.Workspaces.Add(workspace);
            db.Insights.Add(insight);
            db.Categories.Add(new Category { Name = "Unused" });
            db.SaveChanges();

            // act
            ModelHub.RemoveOrphanCategories();
            var categories = db.Categories.AsNoTracking().OrderBy(x => x.Name).Select(x => x.Name).ToList();
            var loaded = db.Insights.AsNoTracking().Include(x => x.Categories).Single();

            // validation
            Assert.Equal(["Insight only", "Shared", "Workspace only"], categories);
            Assert.Equal(2, loaded.Categories.Count);
        }

        /// <summary>
        /// A decision is stored only while the object is at the revision it was made on, compared
        /// in the transaction of the real provider.
        /// </summary>
        [Fact]
        public void Decision_ComparesTheRevisionOfTheObject()
        {
            var workspaceId = Guid.NewGuid();
            var classId = Guid.NewGuid();
            var objectId = Guid.NewGuid();
            var approvalId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Database.Migrate();
                db.Workspaces.Add(new Workspace { Id = workspaceId, Key = "DEC", Name = "Decisions" });
                db.Classes.Add(new Class { Id = classId, Name = "Ticket", WorkspaceId = workspaceId });
                db.Objects.Add(new Entities.Object(objectId) { Key = "DEC-1", Summary = "First", WorkspaceId = workspaceId, ClassId = classId });
                db.Approvals.Add(new Approval { Id = approvalId, ObjectId = objectId, PolicyId = Guid.NewGuid(), Steps = "[]", Requested = DateTime.UtcNow, StepStarted = DateTime.UtcNow, Version = Guid.NewGuid() });
                db.SaveChanges();
            }

            ApprovalDecision Decision() => new() { Id = Guid.NewGuid(), ApprovalId = approvalId, IdentityId = Guid.NewGuid(), Decided = DateTime.UtcNow };

            var approval = ModelHub.GetApproval(approvalId);

            approval.State = ApprovalState.Approved;

            Assert.Throws<ObjectVersionConflictException>(() => ModelHub.UpdateApproval(approval, Decision(), 1));
            Assert.Equal(ApprovalState.Pending, ModelHub.GetApproval(approvalId).State);
            Assert.Empty(ModelHub.GetApproval(approvalId).Decisions);

            Assert.True(ModelHub.UpdateApproval(approval, Decision(), 0));
            Assert.Equal(ApprovalState.Approved, ModelHub.GetApproval(approvalId).State);
            Assert.Single(ModelHub.GetApproval(approvalId).Decisions);
        }

        /// <summary>
        /// A comment and a relation go only at the state the caller read, on the real provider:
        /// the time read back is the one compared.
        /// </summary>
        [Fact]
        public void ConditionalDeletion_ComparesTheStoredState()
        {
            var workspaceId = Guid.NewGuid();
            var classId = Guid.NewGuid();
            var first = Guid.NewGuid();
            var second = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var commentId = Guid.NewGuid();
            var relationId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Database.Migrate();
                db.Workspaces.Add(new Workspace { Id = workspaceId, Key = "CND", Name = "Conditional" });
                db.Classes.Add(new Class { Id = classId, Name = "Ticket", WorkspaceId = workspaceId });
                db.Objects.Add(new Entities.Object(first) { Key = "CND-1", Summary = "First", WorkspaceId = workspaceId, ClassId = classId });
                db.Objects.Add(new Entities.Object(second) { Key = "CND-2", Summary = "Second", WorkspaceId = workspaceId, ClassId = classId });
                db.Identities.Add(new Identity(authorId) { Name = "Author", UserName = "author", Email = "author@example.org" });
                db.Comments.Add(new Comment { Id = commentId, ObjectId = first, AuthorId = authorId, Content = "Hello", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.ObjectRelations.Add(new ObjectRelation { Id = relationId, SourceObjectId = first, TargetObjectId = second, TypeKey = "blocks", Created = DateTime.UtcNow, Updated = DateTime.UtcNow });
                db.SaveChanges();
            }

            DateTime comment;
            DateTime relation;

            using (var db = ModelHub.CreateDbContext())
            {
                comment = db.Comments.Single(x => x.Id == commentId).Updated;
                relation = db.ObjectRelations.Single(x => x.Id == relationId).Updated;
            }

            Assert.False(ModelHub.TryDeleteComment(commentId, comment.AddTicks(1)));
            Assert.False(ModelHub.TryRemoveObjectRelation(relationId, relation.AddTicks(1)));
            Assert.True(ModelHub.TryDeleteComment(commentId, comment));
            Assert.True(ModelHub.TryRemoveObjectRelation(relationId, relation));
            Assert.False(ModelHub.TryDeleteComment(commentId, comment));
            Assert.False(ModelHub.TryRemoveObjectRelation(relationId, relation));

            using var check = ModelHub.CreateDbContext();

            Assert.Equal(string.Empty, check.Comments.Single(x => x.Id == commentId).Content);
            Assert.Empty(check.ObjectRelations);
        }
    }
}
