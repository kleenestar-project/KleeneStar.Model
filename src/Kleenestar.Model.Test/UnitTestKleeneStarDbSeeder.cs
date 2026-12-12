using KleeneStar.Model.Entities;
using KleeneStar.Model.Integrity;
using KleeneStar.Model.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KleeneStar.Model.Test
{
    /// <summary>
    /// Contains unit tests for the base seed (<see cref="KleeneStarDbSeeder"/>): the data every
    /// database is created with. The demo data is tested in <c>KleeneStar.Seeder.Test</c>.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestKleeneStarDbSeeder
    {
        /// <summary>
        /// Verifies that the base seed writes the base data and nothing of the demo data.
        /// </summary>
        [Fact]
        public async Task SeedWritesTheBaseDataOnly()
        {
            await using var db = InMemoryDbContextFactory.Create($"SeedBaseData_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            Assert.Single(db.Maintenances);
            Assert.Single(db.Brandings);
            Assert.Equal
            (
                new[] { Group.AdministratorsId, Group.AuthenticatedId, Group.AnonymousId }.OrderBy(x => x),
                db.Groups.Select(x => x.Id).ToList().OrderBy(x => x)
            );
            Assert.Equal(KleeneStarDbSeeder.AdministratorId, Assert.Single(db.Identities).Id);
            Assert.Equal(4, db.StatusCategories.Count());
            Assert.Single(db.StatusCategories, x => x.IsDefault);
            Assert.Equal(8, db.ObjectRelationTypes.Count());
            Assert.Single(db.AuditEvents);

            Assert.Empty(db.Categories);
            Assert.Empty(db.Tenants);
            Assert.Empty(db.Workspaces);
            Assert.Empty(db.Classes);
            Assert.Empty(db.Objects);
            Assert.Empty(db.PermissionAssignments);
        }

        /// <summary>
        /// Verifies that the administrator is internal, a member of the administrators group, and
        /// signs in with the initial password.
        /// </summary>
        [Fact]
        public async Task SeedAdministratorSignsInWithTheInitialPassword()
        {
            await using var db = InMemoryDbContextFactory.Create($"SeedAdministrator_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            var admin = db.Identities
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Group)
                .Single();

            Assert.Equal(KleeneStarDbSeeder.AdministratorUserName, admin.UserName);
            Assert.Equal(KleeneStarDbSeeder.AdministratorName, admin.Name);
            Assert.Equal("admin@kleenestar.org", admin.Email);
            Assert.Null(admin.AuthenticationSource);
            Assert.Null(admin.TenantId);
            Assert.NotNull(admin.PasswordChanged);
            Assert.Contains(admin.GroupMemberships, x => x.Group.Id == Group.AdministratorsId);
            Assert.True(IdentityPassword.IsUsable(admin.PasswordHash));
            Assert.Equal(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, "not the initial password"));

            if (KleeneStarDbSeeder.RandomAdministratorPassword)
            {
                // a release build never signs the administrator in with the published password
                Assert.Equal(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, KleeneStarDbSeeder.InitialPassword));
            }
            else
            {
                Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, KleeneStarDbSeeder.InitialPassword));
            }
        }

        /// <summary>
        /// Verifies that the administrator password is the initial password outside the
        /// <c>Release</c> configuration and otherwise a fresh random one of twenty characters.
        /// </summary>
        [Fact]
        public void CreateAdministratorPasswordFollowsTheConfiguration()
        {
            var first = KleeneStarDbSeeder.CreateAdministratorPassword();
            var second = KleeneStarDbSeeder.CreateAdministratorPassword();

            if (KleeneStarDbSeeder.RandomAdministratorPassword)
            {
                Assert.Equal(20, first.Length);
                Assert.NotEqual(KleeneStarDbSeeder.InitialPassword, first);
                Assert.NotEqual(first, second);
                Assert.All(first, x => Assert.True(char.IsAsciiLetterOrDigit(x)));
            }
            else
            {
                Assert.Equal(KleeneStarDbSeeder.InitialPassword, first);
                Assert.Equal(KleeneStarDbSeeder.InitialPassword, second);
            }
        }

        /// <summary>
        /// Verifies that a placeholder hash is replaced by the initial password while a password
        /// somebody set is left unchanged.
        /// </summary>
        [Fact]
        public async Task SeedReplacesPasswordPlaceholders()
        {
            var name = $"SeedReplacesPasswordPlaceholders_{Guid.NewGuid()}";
            var otherId = Guid.NewGuid();

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                var admin = db.Identities.Single(x => x.Id == KleeneStarDbSeeder.AdministratorId);
                admin.PasswordHash = "$seed$v1$fb4e111dbf8b4c1cb95e0f6579f7f72f";

                var other = new Identity(otherId) { Name = "Other", UserName = "other", Email = "other@example.org" };
                other.PasswordHash = IdentityPassword.Hash(other, "own password");
                db.Identities.Add(other);

                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                var admin = db.Identities.Single(x => x.Id == KleeneStarDbSeeder.AdministratorId);
                var other = db.Identities.Single(x => x.Id == otherId);

                Assert.True(IdentityPassword.IsUsable(admin.PasswordHash));
                Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, KleeneStarDbSeeder.InitialPassword));
                Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(other, "own password"));
                Assert.Equal(PasswordVerificationResult.Failed, IdentityPassword.Verify(other, KleeneStarDbSeeder.InitialPassword));
            }
        }

        /// <summary>
        /// Verifies that a configured initial password is the one the administrator signs in
        /// with, and that a configured change requirement is stored on the account.
        /// </summary>
        [Fact]
        public async Task SeedAdministratorTakesTheConfiguredPassword()
        {
            await using var db = InMemoryDbContextFactory.Create($"SeedConfiguredPassword_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db, new AdministratorSettings
            {
                InitialPassword = "configured passphrase",
                RequirePasswordChange = true
            });

            var admin = db.Identities.Single();

            Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, "configured passphrase"));
            Assert.Equal(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, KleeneStarDbSeeder.InitialPassword));
            Assert.True(admin.PasswordChangeRequired);
        }

        /// <summary>
        /// Verifies that a configured password no sign-in would accept is refused before the
        /// account is created, and that the longest accepted one is taken.
        /// </summary>
        [Fact]
        public async Task SeedAdministratorRefusesAnOverlongPassword()
        {
            await using (var db = InMemoryDbContextFactory.Create($"SeedOverlongPassword_{Guid.NewGuid()}"))
            {
                var error = await Assert.ThrowsAsync<InvalidOperationException>(() => KleeneStarDbSeeder.SeedAsync(db, new AdministratorSettings
                {
                    InitialPassword = new string('x', IdentityPassword.MaximumLength + 1)
                }));

                Assert.Contains(nameof(AdministratorSettings.InitialPassword), error.Message);
                Assert.DoesNotContain(db.Identities, x => x.Id == KleeneStarDbSeeder.AdministratorId);
            }

            await using (var db = InMemoryDbContextFactory.Create($"SeedLongestPassword_{Guid.NewGuid()}"))
            {
                var longest = new string('x', IdentityPassword.MaximumLength);

                await KleeneStarDbSeeder.SeedAsync(db, new AdministratorSettings { InitialPassword = longest });

                Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(db.Identities.Single(), longest));
            }
        }

        /// <summary>
        /// Verifies the built-in choices: a blank configured password counts as none, and the
        /// change is required exactly where the password is random.
        /// </summary>
        [Fact]
        public async Task SeedAdministratorFollowsTheBuiltInChoices()
        {
            await using var db = InMemoryDbContextFactory.Create($"SeedBuiltInChoices_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db, new AdministratorSettings { InitialPassword = "  " });

            var admin = db.Identities.Single();

            Assert.Equal(KleeneStarDbSeeder.RandomAdministratorPassword, admin.PasswordChangeRequired);
            Assert.Equal
            (
                KleeneStarDbSeeder.RandomAdministratorPassword,
                IdentityPassword.Verify(admin, KleeneStarDbSeeder.InitialPassword) == PasswordVerificationResult.Failed
            );
        }

        /// <summary>
        /// Verifies that the recovery makes a disabled, external, tenant-bound administrator
        /// without group membership an active internal administrator again, and keeps its password.
        /// </summary>
        [Fact]
        public async Task RestoreAdministratorRepairsTheAccount()
        {
            var name = $"RestoreAdministrator_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db, new AdministratorSettings { InitialPassword = "kept passphrase" });

                var tenant = new Tenant { Name = "Elsewhere" };
                db.Tenants.Add(tenant);

                var admin = db.Identities.Include(x => x.GroupMemberships).Single();
                admin.State = IdentityState.Disabled;
                admin.AuthenticationSource = "ldap";
                admin.ExternalSubject = "cn=admin";
                admin.Tenant = tenant;
                admin.GroupMemberships.Clear();

                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                Assert.Equal(new AdministratorRestoreResult(true, KleeneStarDbSeeder.AdministratorUserName), KleeneStarDbSeeder.RestoreAdministrator(db));
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                var admin = db.Identities
                    .Include(x => x.GroupMemberships)
                        .ThenInclude(x => x.Group)
                    .Single();

                Assert.Equal(IdentityState.Active, admin.State);
                Assert.Null(admin.AuthenticationSource);
                Assert.Null(admin.ExternalSubject);
                Assert.Null(admin.TenantId);
                Assert.Contains(admin.GroupMemberships, x => x.Group.Id == Group.AdministratorsId);
                Assert.NotEqual(PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, "kept passphrase"));
            }
        }

        /// <summary>
        /// Verifies that the recovery creates a deleted administrator anew, without a password,
        /// and refuses when another account took its user name.
        /// </summary>
        [Fact]
        public async Task RestoreAdministratorRecreatesAMissingAccount()
        {
            await using (var db = InMemoryDbContextFactory.Create($"RestoreMissing_{Guid.NewGuid()}"))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                db.Identities.Remove(db.Identities.Single());
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);

                Assert.Equal(new AdministratorRestoreResult(true, KleeneStarDbSeeder.AdministratorUserName), KleeneStarDbSeeder.RestoreAdministrator(db));

                var admin = db.Identities
                    .Include(x => x.GroupMemberships)
                        .ThenInclude(x => x.Group)
                    .Single();

                Assert.Equal(KleeneStarDbSeeder.AdministratorId, admin.Id);
                Assert.Null(admin.PasswordHash);
                Assert.Contains(admin.GroupMemberships, x => x.Group.Id == Group.AdministratorsId);
            }

            await using (var db = InMemoryDbContextFactory.Create($"RestoreTaken_{Guid.NewGuid()}"))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                db.Identities.Remove(db.Identities.Single());
                db.Identities.Add(new Identity(Guid.NewGuid()) { Name = "Someone", UserName = "Admin", Email = "someone@example.org" });
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);

                Assert.False(KleeneStarDbSeeder.RestoreAdministrator(db).Restored);
                Assert.DoesNotContain(db.Identities, x => x.Id == KleeneStarDbSeeder.AdministratorId);
            }
        }

        /// <summary>
        /// Verifies that the recovery answers the user name a renamed administrator signs in
        /// with, which it keeps.
        /// </summary>
        [Fact]
        public async Task RestoreAdministratorAnswersTheStoredUserName()
        {
            await using var db = InMemoryDbContextFactory.Create($"RestoreRenamed_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            db.Identities.Single().UserName = "chief";
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            Assert.Equal(new AdministratorRestoreResult(true, "chief"), KleeneStarDbSeeder.RestoreAdministrator(db));
            Assert.Equal("chief", db.Identities.Single().UserName);
        }

        /// <summary>
        /// Verifies that an administrator without a user name gets its own back while nobody
        /// else holds it, and is otherwise restored to sign in by its e-mail address - a
        /// success either way, not the conflict of a taken user name.
        /// </summary>
        [Fact]
        public async Task RestoreAdministratorWithoutUserName()
        {
            await using (var db = InMemoryDbContextFactory.Create($"RestoreNoUserName_{Guid.NewGuid()}"))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                db.Identities.Single().UserName = null;
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);

                Assert.Equal(new AdministratorRestoreResult(true, KleeneStarDbSeeder.AdministratorUserName), KleeneStarDbSeeder.RestoreAdministrator(db));
                Assert.Equal(KleeneStarDbSeeder.AdministratorUserName, db.Identities.Single().UserName);
            }

            await using (var db = InMemoryDbContextFactory.Create($"RestoreNoUserNameTaken_{Guid.NewGuid()}"))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                var admin = db.Identities.Single();
                admin.UserName = "";
                admin.Email = "chief@example.org";
                db.Identities.Add(new Identity(Guid.NewGuid()) { Name = "Someone", UserName = "Admin", Email = "someone@example.org" });
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);

                Assert.Equal(new AdministratorRestoreResult(true, "chief@example.org"), KleeneStarDbSeeder.RestoreAdministrator(db));
                Assert.Equal("", db.Identities.Single(x => x.Id == KleeneStarDbSeeder.AdministratorId).UserName);
            }
        }

        /// <summary>
        /// Verifies that a second run changes no count.
        /// </summary>
        [Fact]
        public async Task SeedIsIdempotent()
        {
            var name = $"SeedIsIdempotent_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                Assert.Single(db.Maintenances);
                Assert.Single(db.Brandings);
                Assert.Equal(3, db.Groups.Count());
                Assert.Single(db.Identities);
                Assert.Equal(1, db.Identities.Include(x => x.GroupMemberships).Sum(x => x.GroupMemberships.Count));
                Assert.Equal(4, db.StatusCategories.Count());
                Assert.Equal(8, db.ObjectRelationTypes.Count());
                Assert.Single(db.AuditEvents);
            }
        }

        /// <summary>
        /// Verifies that the built-in groups are added to a store that lacks them, without any
        /// permission grant.
        /// </summary>
        [Fact]
        public async Task SeedBuiltInGroupsIntoAnEarlierStore()
        {
            var name = $"SeedBuiltInGroups_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);

                db.Groups.RemoveRange(db.Groups.Where(x => x.Id == Group.AuthenticatedId || x.Id == Group.AnonymousId));
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                Assert.Contains(db.Groups, x => x.Id == Group.AuthenticatedId);
                Assert.Contains(db.Groups, x => x.Id == Group.AnonymousId);
                Assert.Empty(db.PermissionAssignments);
            }
        }

        /// <summary>
        /// Verifies that the genesis event anchors the chain and counts the base data, and that
        /// <see cref="KleeneStarDbSeeder.RecordSeed"/> appends a verifiable event onto it.
        /// </summary>
        [Fact]
        public async Task SeedAuditGenesisAndRecordSeed()
        {
            await using var db = InMemoryDbContextFactory.Create($"SeedAudit_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            var genesis = db.AuditEvents.Include(x => x.Deltas).Single();

            Assert.Equal(1, genesis.Sequence);
            Assert.Equal(string.Empty, genesis.PreviousHash);
            Assert.Equal(AuditAction.Seeded, genesis.Action);
            Assert.Equal(KleeneStarDbSeeder.AuditAgent, genesis.Agent);
            Assert.True(AuditSeal.Verify(genesis, string.Empty));
            Assert.Equal("1", genesis.Deltas.Single(x => x.Attribute == "identities").NewValue);
            Assert.Equal("0", genesis.Deltas.Single(x => x.Attribute == "workspaces").NewValue);

            KleeneStarDbSeeder.RecordSeed(db, "test.seed");

            var appended = db.AuditEvents.AsNoTracking().Include(x => x.Deltas).Single(x => x.Sequence == 2);

            Assert.Equal("test.seed", appended.Agent);
            Assert.Equal(genesis.Hash, appended.PreviousHash);
            Assert.True(AuditSeal.Verify(appended, genesis.Hash));
        }
    }
}
