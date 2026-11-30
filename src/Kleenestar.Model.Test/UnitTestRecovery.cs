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
        /// Upgrades an existing database and preserves field options after removing planning and catalogs.
        /// </summary>
        [Fact]
        public void RemovingPlanningAndCatalogs_PreservesFieldOptions()
        {
            // arrange
            using var db = ModelHub.CreateDbContext();
            db.GetService<IMigrator>().Migrate("20261129165047_InitialCreate");
            var workspace = new Workspace { Key = "UPGRADE", Name = "Upgrade" };
            var owner = new Class { WorkspaceId = workspace.Id, Name = "Device" };
            var field = new Field { ClassId = owner.Id, Name = "Location", FieldType = FieldType.Selection, Options = ["Berlin"] };
            db.Workspaces.Add(workspace);
            db.Classes.Add(owner);
            db.Fields.Add(field);
            db.SaveChanges();
            db.Database.ExecuteSql($"""
                INSERT INTO WorkspacePlanning (Guid, Workspace, TimeTracking)
                VALUES ({Guid.NewGuid()}, {workspace.Id}, 1)
                """);
            db.Database.ExecuteSql($"""
                INSERT INTO ValueCatalog (Guid, Workspace, Name, Created, Updated, CurrentVersion, Source, State)
                VALUES ({Guid.NewGuid()}, {workspace.Id}, 'Locations', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 1, 0, 0)
                """);
            db.ChangeTracker.Clear();

            // act
            db.Database.Migrate();

            // validation
            Assert.Equal(workspace.Id, db.Workspaces.Single().Id);
            Assert.Equal("Berlin", Assert.Single(db.Fields.Single().Options));
            Assert.Empty(db.Database.SqlQueryRaw<string>("""
                SELECT name AS Value FROM sqlite_master WHERE type = 'table' AND name IN
                ('FieldCatalogBinding', 'IdentityCapacity', 'ObjectPlanning', 'ValueCatalogVersion',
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
    }
}
