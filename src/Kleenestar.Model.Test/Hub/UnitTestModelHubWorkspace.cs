using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using WebExpress.WebIndex.Queries;
using WebExpress.WebUI.WebIcon;

namespace Kleenestar.Model.Test.Hub
{
    /// <summary>
    /// Provides unit tests for the ModelHub workspace.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestModelHubWorkspace
    {
        /// <summary>
        /// Verifies that all workspaces can be retrieved from the database and that the expected number of workspaces
        /// is returned.
        /// </summary>
        [Fact]
        public void AllWorkspaces()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "AllWorkspaces",
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace { Id = Guid.NewGuid(), Name = "A", Key = "A" });
                db.Workspaces.Add(new Workspace { Id = Guid.NewGuid(), Name = "B", Key = "B" });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>());

            // validation
            Assert.Equal(2, result.Count());
        }

        /// <summary>
        /// Verifies that the workspace filtering functionality returns only workspaces matching the specified
        /// predicate.
        /// </summary>
        [Fact]
        public void FilteredWorkspaces()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "FilteredWorkspaces",
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "A",
                    Key = "Alpha",
                    Icon = ImageIcon.FromString("/icon")
                });
                db.Workspaces.Add(new Workspace { Id = Guid.NewGuid(), Name = "B", Key = "Beta" });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>().Where(x => x.Key.StartsWith("A")))
                .ToList();

            // validation
            Assert.Single(result);
            Assert.Equal("Alpha", result[0].Key);
            Assert.Equal("/icon", result[0].Icon?.Uri?.ToString());
        }

        /// <summary>
        /// Verifies that a workspace is added only if it does not already exist in the database.
        /// </summary>
        [Fact]
        public void AddWorkspaceWhenNotExists()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "AddWorkspaceWhenNotExists",
                Assembly = "KleeneStar.Model.Test"
            };

            var ws = new Workspace { Id = Guid.NewGuid(), Name = "A", Key = "Unique" };

            // act
            ModelHub.Add(ws);

            // validation
            using var db = ModelHub.CreateDbContext();
            Assert.Single(db.Workspaces);
        }

        /// <summary>
        /// Verifies that adding a null workspace throws an argument null exception.
        /// </summary>
        [Fact]
        public void AddNullWorkspaceThrows()
        {
            // act & validation
            Assert.Throws<ArgumentNullException>(() => ModelHub.Add((Workspace)null));
        }

        /// <summary>
        /// Verifies that adding a workspace with a key that differs only in case from an 
        /// existing workspace does not result in duplicate entries.
        /// </summary>
        [Fact]
        public void AddWorkspaceWhenKeyExists()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "AddWorkspaceWhenKeyExists",
                Assembly = "KleeneStar.Model.Test"
            };

            var ws1 = new Workspace { Id = Guid.NewGuid(), Name = "A", Key = "Same" };
            var ws2 = new Workspace { Id = Guid.NewGuid(), Name = "B", Key = "same" }; // case-insensitive

            // act
            ModelHub.Add(ws1);
            ModelHub.Add(ws2);

            // validation
            using var db = ModelHub.CreateDbContext();
            Assert.Single(db.Workspaces);
        }

        /// <summary>
        /// Removes an existing workspace from the database and verifies that it has been deleted.
        /// </summary>
        [Fact]
        public void RemoveExistingWorkspace()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "RemoveExistingWorkspace",
                Assembly = "KleeneStar.Model.Test"
            };

            var id = Guid.NewGuid();

            using var db = ModelHub.CreateDbContext();
            var workspace = new Workspace { Id = id, Name = "A", Key = "X" };
            db.Workspaces.Add(workspace);
            db.SaveChanges();

            // act
            ModelHub.Remove(workspace);

            // validation
            using var db2 = ModelHub.CreateDbContext();
            Assert.Empty(db2.Workspaces);
        }

        /// <summary>
        /// Verifies that removing a workspace that does not exist in the database does not 
        /// result in an error and leaves the workspace collection empty.
        /// </summary>
        [Fact]
        public void RemoveWhenWorkspaceNotExists()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "RemoveWhenWorkspaceNotExists",
                Assembly = "KleeneStar.Model.Test"
            };

            var id = Guid.NewGuid();

            // act
            ModelHub.Remove(new Workspace { RawId = 1, Id = id });

            // validation
            using var db = ModelHub.CreateDbContext();
            Assert.Empty(db.Workspaces);
        }

        /// <summary>
        /// Updates an existing workspace in the database and verifies that the changes are persisted.
        /// </summary>
        [Fact]
        public void UpdateExistingWorkspace()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "UpdateExistingWorkspace",
                Assembly = "KleeneStar.Model.Test"
            };

            using var db = ModelHub.CreateDbContext();
            var workspace = new Workspace { Id = Guid.NewGuid(), Name = "Original", Key = "K" };
            db.Workspaces.Add(workspace);
            db.SaveChanges();

            // act
            workspace.Name = "Updated";
            ModelHub.Update(workspace);

            // validation
            using var db2 = ModelHub.CreateDbContext();
            Assert.Equal("Updated", db2.Workspaces.Single().Name);
        }

        /// <summary>
        /// A workspace is read without its classes and objects, and updating such a workspace
        /// leaves the classes and objects of the store in place.
        /// </summary>
        [Fact]
        public void UpdateWorkspaceReadWithoutObjectsKeepsClassesAndObjects()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "UpdateWorkspaceReadWithoutObjectsKeepsClassesAndObjects",
                Assembly = "KleeneStar.Model.Test"
            };

            var workspaceId = Guid.NewGuid();
            var classId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace { Id = workspaceId, Name = "Original", Key = "K" });
                db.Classes.Add(new Class { Id = classId, Name = "Ticket", WorkspaceId = workspaceId });
                db.Objects.Add(new KleeneStar.Model.Entities.Object(Guid.NewGuid()) { Key = "K-1", Summary = "First", WorkspaceId = workspaceId, ClassId = classId });
                db.SaveChanges();
            }

            // act
            var workspace = ModelHub.GetWorkspaces(new Query<Workspace>().Where(x => x.Id == workspaceId)).Single();
            workspace.Name = "Updated";
            ModelHub.Update(workspace);

            // validation
            Assert.Empty(workspace.Classes);
            Assert.Empty(workspace.Objects);

            using var check = ModelHub.CreateDbContext();
            Assert.Equal("Updated", check.Workspaces.Single().Name);
            Assert.Single(check.Classes);
            Assert.Single(check.Objects);
        }

        /// <summary>
        /// Verifies that updating a null workspace throws an argument null exception.
        /// </summary>
        [Fact]
        public void UpdateNullWorkspaceThrows()
        {
            // act & validation
            Assert.Throws<ArgumentNullException>(() => ModelHub.Update((Workspace)null));
        }

        /// <summary>
        /// Verifies that the Sealed property can be persisted and retrieved.
        /// </summary>
        [Fact]
        public void PersistSealedProperty()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "PersistSealedProperty",
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Sealed WS",
                    Key = "SEALED",
                    Sealed = true
                });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>()).ToList();

            // validation
            Assert.Single(result);
            Assert.True(result[0].Sealed);
        }

        /// <summary>
        /// Verifies that the Abstract property can be persisted and retrieved.
        /// </summary>
        [Fact]
        public void PersistAbstractProperty()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "PersistAbstractProperty",
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Abstract WS",
                    Key = "BASE",
                    Abstract = true
                });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>()).ToList();

            // validation
            Assert.Single(result);
            Assert.True(result[0].Abstract);
        }

        /// <summary>
        /// Verifies that the AccessModifier property can be persisted and retrieved.
        /// </summary>
        [Theory]
        [InlineData(WorkspaceAccessModifier.Private)]
        [InlineData(WorkspaceAccessModifier.Protected)]
        [InlineData(WorkspaceAccessModifier.Public)]
        [InlineData(WorkspaceAccessModifier.Internal)]
        public void PersistAccessModifier(WorkspaceAccessModifier accessModifier)
        {
            // arrange
            var dbName = $"PersistAccessModifier_{accessModifier}";
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = dbName,
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "AM WS",
                    Key = "AM",
                    AccessModifier = accessModifier
                });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>()).ToList();

            // validation
            Assert.Single(result);
            Assert.Equal(accessModifier, result[0].AccessModifier);
        }

        /// <summary>
        /// Verifies that the Inherited self-referencing relationship can be persisted and retrieved.
        /// </summary>
        [Fact]
        public void PersistInheritedWorkspace()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "PersistInheritedWorkspace",
                Assembly = "KleeneStar.Model.Test"
            };

            var parentId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Workspaces.Add(new Workspace
                {
                    Id = parentId,
                    Name = "Parent",
                    Key = "PARENT"
                });
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Child",
                    Key = "CHILD",
                    InheritedId = parentId
                });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>().Where(x => x.Key == "CHILD"))
                .ToList();

            // validation
            Assert.Single(result);
            Assert.Equal(parentId, result[0].InheritedId);
            Assert.NotNull(result[0].Inherited);
            Assert.Equal("Parent", result[0].Inherited.Name);
        }

        /// <summary>
        /// Verifies that tenants can be associated with a workspace through the many-to-many relationship.
        /// </summary>
        [Fact]
        public void PersistWorkspaceWithTenants()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "PersistWorkspaceWithTenants",
                Assembly = "KleeneStar.Model.Test"
            };

            using (var db = ModelHub.CreateDbContext())
            {
                var t1 = new Tenant { Id = Guid.NewGuid(), Name = "Tenant A" };
                var t2 = new Tenant { Id = Guid.NewGuid(), Name = "Tenant B" };
                db.Tenants.AddRange(t1, t2);
                db.SaveChanges();

                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Multi-Tenant WS",
                    Key = "MT",
                    Tenants = [t1, t2]
                });
                db.SaveChanges();
            }

            // act
            var result = ModelHub.GetWorkspaces(new Query<Workspace>()).ToList();

            // validation
            Assert.Single(result);
            Assert.Equal(2, result[0].Tenants.Count);
        }

        /// <summary>
        /// Verifies that a workspace added with stored tenants read elsewhere binds them, rather
        /// than inserting the tenants a second time.
        /// </summary>
        [Fact]
        public void AddWorkspaceWithStoredTenants()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "AddWorkspaceWithStoredTenants",
                Assembly = "KleeneStar.Model.Test"
            };

            var tenantId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Tenants.Add(new Tenant { Id = tenantId, Name = "Tenant A" });
                db.SaveChanges();
            }

            Tenant stored;

            using (var db = ModelHub.CreateDbContext())
            {
                stored = db.Tenants.AsNoTracking().Single();
            }

            // act
            ModelHub.Add(new Workspace { Id = Guid.NewGuid(), Name = "WS", Key = "WS", Tenants = [stored] });

            // validation
            var result = ModelHub.GetWorkspaces(new Query<Workspace>()).Single();
            Assert.Equal([tenantId], result.Tenants.Select(x => x.Id));

            using var check = ModelHub.CreateDbContext();
            Assert.Single(check.Tenants);
        }

        /// <summary>
        /// Verifies that updating a workspace replaces its tenant assignments with the ones it
        /// carries.
        /// </summary>
        [Fact]
        public void UpdateWorkspaceReplacesTenants()
        {
            // arrange
            ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
            {
                ConnectionString = "UpdateWorkspaceReplacesTenants",
                Assembly = "KleeneStar.Model.Test"
            };

            var workspaceId = Guid.NewGuid();
            var first = new Tenant { Id = Guid.NewGuid(), Name = "Tenant A" };
            var second = new Tenant { Id = Guid.NewGuid(), Name = "Tenant B" };

            using (var db = ModelHub.CreateDbContext())
            {
                db.Tenants.AddRange(first, second);
                db.Workspaces.Add(new Workspace { Id = workspaceId, Name = "WS", Key = "WS", Tenants = [first] });
                db.SaveChanges();
            }

            Tenant stored;

            using (var db = ModelHub.CreateDbContext())
            {
                stored = db.Tenants.AsNoTracking().Single(x => x.Id == second.Id);
            }

            // act
            var workspace = ModelHub.GetWorkspaces(new Query<Workspace>().Where(x => x.Id == workspaceId)).Single();
            workspace.Tenants = [stored];
            ModelHub.Update(workspace);

            // validation
            var result = ModelHub.GetWorkspaces(new Query<Workspace>().Where(x => x.Id == workspaceId)).Single();
            Assert.Equal([second.Id], result.Tenants.Select(x => x.Id));

            using var check = ModelHub.CreateDbContext();
            Assert.Equal(2, check.Tenants.Count());
        }

        /// <summary>
        /// Verifies that removing a null workspace throws an argument null exception.
        /// </summary>
        [Fact]
        public void RemoveNullWorkspaceThrows()
        {
            // act & validation
            Assert.Throws<ArgumentNullException>(() => ModelHub.Remove((Workspace)null));
        }

        ///// <summary>
        ///// Verifies that permission profiles can be associated with a workspace through the one-to-many relationship.
        ///// </summary>
        //[Fact]
        //public void PersistWorkspaceWithPermissionProfiles()
        //{
        //    // arrange
        //    ModelHub.DatabaseSettings = new KleeneStar.Model.Settings.DatabaseSettings()
        //    {
        //        ConnectionString = "PersistWorkspaceWithPermissionProfiles",
        //        Assembly = "KleeneStar.Model.Test"
        //    };

        //    using (var db = ModelHub.CreateDbContext())
        //    {
        //        var group1 = new Group { Id = Guid.NewGuid(), Name = "Admin" };
        //        var group2 = new Group { Id = Guid.NewGuid(), Name = "Viewer" };
        //        db.Groups.AddRange(group1, group2);

        //        var policy = new Policy { Id = Guid.NewGuid(), Name = "workspace_admin_policy" };
        //        db.Policies.Add(policy);
        //        db.SaveChanges();

        //        var workspaceId = Guid.NewGuid();
        //        db.Workspaces.Add(new Workspace
        //        {
        //            Id = workspaceId,
        //            Name = "Profiled WS",
        //            Key = "PP"
        //        });
        //        db.SaveChanges();

        //        var p1 = new PermissionProfile { Id = Guid.NewGuid(), GroupId = group1.Id, PolicyId = policy.Id, WorkspaceId = workspaceId };
        //        var p2 = new PermissionProfile { Id = Guid.NewGuid(), GroupId = group2.Id, PolicyId = policy.Id, WorkspaceId = workspaceId };
        //        db.PermissionProfiles.AddRange(p1, p2);
        //        db.SaveChanges();
        //    }

        //    // act
        //    var result = ModelHub.GetWorkspaces(new Query<Workspace>()).ToList();

        //    // validation
        //    Assert.Single(result);
        //    Assert.Equal(2, result[0].PermissionProfiles.Count);
        //}
    }
}
