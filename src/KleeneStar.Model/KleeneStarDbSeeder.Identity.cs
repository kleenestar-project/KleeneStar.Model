using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Cryptography;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides methods for seeding the database with initial data required for application operation.
    /// </summary>
    public static partial class KleeneStarDbSeeder
    {
        /// <summary>
        /// The id of the administrator account a fresh database starts with.
        /// </summary>
        public static readonly Guid AdministratorId = Guid.Parse("77087646-B13A-44B1-9BAC-6E66443CEDFD");

        /// <summary>
        /// The user name of the administrator account a fresh database starts with.
        /// </summary>
        public const string AdministratorUserName = "admin";

        /// <summary>
        /// The display name of the administrator account a fresh database starts with.
        /// </summary>
        public const string AdministratorName = "Admin User";

        /// <summary>
        /// The password the administrator account of a fresh database signs in with outside the
        /// <c>Release</c> configuration, and the password of the seeded demo accounts.
        /// </summary>
        /// <remarks>
        /// Published with the source. A <c>Release</c> build gives the administrator a random
        /// password instead (<see cref="RandomAdministratorPassword"/>).
        /// </remarks>
        public const string InitialPassword = "kleenestar";

        /// <summary>
        /// Whether the administrator account of a fresh database is given a random password
        /// (<c>Release</c> configuration) instead of <see cref="InitialPassword"/>. Either
        /// password is printed on the console once, when the account is created.
        /// </summary>
        public static readonly bool RandomAdministratorPassword =
#if RELEASE
            true;
#else
            false;
#endif

        /// <summary>
        /// The characters a random administrator password is drawn from: letters and digits
        /// without the ones that are easily mistaken for each other (<c>0 O o 1 l I</c>).
        /// </summary>
        private const string PasswordAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

        /// <summary>
        /// The length of a random administrator password.
        /// </summary>
        private const int PasswordLength = 20;

        /// <summary>
        /// Adds the administrators group (<see cref="Group.AdministratorsId"/>). Account
        /// administration and the administration of unadministered resources are granted to its
        /// members only.
        /// </summary>
        /// <param name="db">The database context to which the group will be added. Cannot be null.</param>
        private static void SeedAdministratorsGroup(KleeneStarDbContext db)
        {
            db.Groups.Add(new Group(Group.AdministratorsId)
            {
                Name = "Admin",
                Description = "Administrators with full system access."
            });
        }

        /// <summary>
        /// Adds the built-in groups with implicit membership (<see cref="Group.AuthenticatedId"/>,
        /// <see cref="Group.AnonymousId"/>) where the store does not carry them.
        /// </summary>
        /// <remarks>
        /// Runs on every start. A permission grant references a stored group, so both groups have
        /// to exist in every store a workspace template grants to.
        /// </remarks>
        /// <param name="db">The database context. Cannot be null.</param>
        /// <returns><see langword="true"/> when a group was added and the context needs saving.</returns>
        private static bool EnsureBuiltInGroups(KleeneStarDbContext db)
        {
            var added = false;

            // both groups are looked up in one statement, since this runs on every start
            var existing = db.Groups
                .Where(x => x.Id == Group.AuthenticatedId || x.Id == Group.AnonymousId)
                .Select(x => x.Id)
                .ToHashSet();

            void ensure(Guid id, string name, string description)
            {
                if (existing.Contains(id))
                {
                    return;
                }

                db.Groups.Add(new Group(id) { Name = name, Description = description });
                added = true;
            }

            ensure(Group.AuthenticatedId, "Signed-in users", "Every signed-in account. Membership is implicit.");
            ensure(Group.AnonymousId, "Anonymous", "Every caller, including visitors who are not signed in. Membership is implicit.");

            return added;
        }

        /// <summary>
        /// Adds the administrator account (<see cref="AdministratorId"/>): internal, without a
        /// tenant, member of the administrators group, signing in as
        /// <see cref="AdministratorUserName"/> with the configured initial password or, without
        /// one, the password of <see cref="CreateAdministratorPassword"/>, which is printed on
        /// the console.
        /// </summary>
        /// <remarks>
        /// Account administration is restricted to the members of the administrators group, so a
        /// database without this account has nobody who can create a second one. A generated
        /// password is written to the console only, never to the log file: the console is what
        /// the person starting the host (or <c>docker compose logs</c>) sees.
        /// </remarks>
        /// <param name="db">The database context to which the account will be added. Cannot be null.</param>
        /// <param name="settings">The settings of the administrator account. Cannot be null.</param>
        /// <exception cref="InvalidOperationException">
        /// The configured initial password is longer than <see cref="IdentityPassword.MaximumLength"/>:
        /// the account could never be signed in to with it, so it is not created at all.
        /// </exception>
        private static void SeedAdministrator(KleeneStarDbContext db, AdministratorSettings settings)
        {
            var configured = settings.ConfiguredInitialPassword;

            if (configured?.Length > IdentityPassword.MaximumLength)
            {
                throw new InvalidOperationException
                (
                    $"The initial password configured in Plugins:kleenestar.core:{AdministratorSettings.Section}:{nameof(AdministratorSettings.InitialPassword)} " +
                    $"is {configured.Length} characters long, but a sign-in accepts at most {IdentityPassword.MaximumLength}. " +
                    "Shorten it or leave it out, then start again; the administrator account was not created."
                );
            }

            var administrator = NewAdministrator(db);
            var password = configured ?? CreateAdministratorPassword();

            administrator.PasswordHash = IdentityPassword.Hash(administrator, password);
            administrator.PasswordChanged = DateTime.UtcNow;
            administrator.PasswordChangeRequired = settings.EffectiveRequirePasswordChange;

            db.Identities.Add(administrator);

            WriteConsoleNotice
            (
                "KleeneStar: the administrator account was created.",
                $"  User name: {AdministratorUserName}",
                configured is null
                    ? $"  Password:  {password}"
                    : $"  Password:  the one configured in Plugins:kleenestar.core:{AdministratorSettings.Section}:{nameof(AdministratorSettings.InitialPassword)}",
                administrator.PasswordChangeRequired
                    ? "  It has to be changed at the first sign-in."
                    : "  Change it after the first sign-in.",
                RandomAdministratorPassword && configured is null
                    ? "  The password is shown only now."
                    : null
            );
        }

        /// <summary>
        /// Restores the access to the administrator account (<see cref="AdministratorId"/>) for
        /// an installation nobody can sign in to any more: the account is made active, internal
        /// and tenant-free again and a member of the administrators group, which is created when
        /// it is gone; an account that is gone itself is created anew, without a password.
        /// </summary>
        /// <remarks>
        /// The password is left alone: whoever still knows it keeps signing in, and a new one is
        /// set through a one-time reset link the caller issues afterwards. A renamed account
        /// keeps its user name; one without a user name gets <see cref="AdministratorUserName"/>
        /// back while nobody else holds it, and signs in with its e-mail address otherwise.
        /// Nothing happens to the other accounts.
        /// </remarks>
        /// <param name="db">The database context. Cannot be null.</param>
        /// <returns>
        /// Whether the account was restored, and what it signs in with.
        /// </returns>
        public static AdministratorRestoreResult RestoreAdministrator(KleeneStarDbContext db)
        {
            ArgumentNullException.ThrowIfNull(db);

            if (!db.Groups.Any(x => x.Id == Group.AdministratorsId))
            {
                SeedAdministratorsGroup(db);
                db.SaveChanges();
            }

            var group = db.Groups.First(x => x.Id == Group.AdministratorsId);
            var administrator = db.Identities
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Group)
                .FirstOrDefault(x => x.Id == AdministratorId);

            if (administrator is null)
            {
                // the user name is unique; an account that took it over is somebody's and stays
                if (IsAdministratorUserNameTaken(db))
                {
                    return AdministratorRestoreResult.Conflict;
                }

                administrator = NewAdministrator(db);
                db.Identities.Add(administrator);
                db.SaveChanges();

                return new AdministratorRestoreResult(true, administrator.UserName);
            }

            administrator.State = IdentityState.Active;
            administrator.AuthenticationSource = null;
            administrator.ExternalSubject = null;
            administrator.TenantId = null;

            // an account without a user name is signed in to by its e-mail address; one with
            // neither could not use the reset link at all
            if (string.IsNullOrWhiteSpace(administrator.UserName) && !IsAdministratorUserNameTaken(db))
            {
                administrator.UserName = AdministratorUserName;
            }

            if (!administrator.GroupMemberships.Any(x => x.Group?.Id == Group.AdministratorsId))
            {
                administrator.GroupMemberships.Add(new IdentityGroupMembership { Group = group });
            }

            db.SaveChanges();

            var login = !string.IsNullOrWhiteSpace(administrator.UserName)
                ? administrator.UserName
                : string.IsNullOrWhiteSpace(administrator.Email) ? null : administrator.Email;

            return new AdministratorRestoreResult(true, login);
        }

        /// <summary>
        /// Determines whether an account holds the user name <see cref="AdministratorUserName"/>,
        /// ignoring case, as a sign-in does.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <returns>True when the user name is taken.</returns>
        private static bool IsAdministratorUserNameTaken(KleeneStarDbContext db)
        {
            return db.Identities.Any(x => x.UserName != null && x.UserName.ToLower() == AdministratorUserName);
        }

        /// <summary>
        /// Builds the administrator account of a fresh database, without a password and not
        /// yet added to the context.
        /// </summary>
        /// <param name="db">The database context holding the administrators group. Cannot be null.</param>
        /// <returns>The account.</returns>
        private static Identity NewAdministrator(KleeneStarDbContext db)
        {
            var administrator = new Identity(AdministratorId)
            {
                Name = AdministratorName,
                UserName = AdministratorUserName,
                Email = "admin@kleenestar.org",
                EmailVerified = true,
                Bio = "Senior Product Designerin · arbeitet an Workflow-Tools im Bereich SaaS. Berlin → Lissabon → Wien.",
                PhoneCountry = "+49",
                Phone = "151 23456789",
                Website = "kleenestar.org",
                Location = "Berlin, Deutschland",
                Position = "Senior Product Designerin",
                Language = "de",
                TimeZone = null,
                DateFormat = "dd.MM.yyyy",
                WeekStart = WeekStart.Monday,
                Role = "Workspace-Admin · Klasse Bug",
                RoleSince = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                Department = "Engineering · QA",
                CostCenter = "CC-4711",
                PersonnelNumber = "A-00482"
            };

            administrator.GroupMemberships =
            [
                .. db.Groups
                    .Where(x => x.Id == Group.AdministratorsId)
                    .Select(x => new IdentityGroupMembership { Group = x })
            ];

            return administrator;
        }

        /// <summary>
        /// Returns the built-in password of the administrator account of a fresh database: a
        /// random one in the <c>Release</c> configuration, otherwise <see cref="InitialPassword"/>.
        /// </summary>
        /// <returns>The password in plain text.</returns>
        public static string CreateAdministratorPassword()
        {
            return RandomAdministratorPassword
                ? RandomNumberGenerator.GetString(PasswordAlphabet, PasswordLength)
                : InitialPassword;
        }

        /// <summary>
        /// Writes a notice framed by rules to the console, where the person starting the host
        /// sees it - and not to the log file, since it may carry a credential.
        /// </summary>
        /// <param name="lines">The lines; <see langword="null"/> entries are left out.</param>
        public static void WriteConsoleNotice(params string[] lines)
        {
            var shown = lines.Where(x => x is not null).ToList();
            var rule = new string('=', shown.Count == 0 ? 0 : shown.Max(x => x.Length));

            Console.WriteLine();
            Console.WriteLine(rule);

            foreach (var line in shown)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine(rule);
            Console.WriteLine();
        }

        /// <summary>
        /// Gives <see cref="InitialPassword"/> to every account whose password hash is a
        /// <c>$seed$</c> placeholder (<see cref="IdentityPassword.SeedPlaceholderPrefix"/>).
        /// </summary>
        /// <remarks>
        /// No password verifies against a placeholder, so such an account cannot sign in. An
        /// account with any other hash is left unchanged; the step runs on every start.
        /// </remarks>
        /// <param name="db">The database context holding the identities. Cannot be null.</param>
        /// <returns><see langword="true"/> when an account was changed.</returns>
        private static bool UpgradeSeedPasswords(KleeneStarDbContext db)
        {
            var placeholders = db.Identities
                .Where(x => x.PasswordHash != null && x.PasswordHash.StartsWith(IdentityPassword.SeedPlaceholderPrefix))
                .ToList();

            foreach (var identity in placeholders)
            {
                identity.PasswordHash = IdentityPassword.Hash(identity, InitialPassword);
                identity.PasswordChanged = DateTime.UtcNow;
            }

            return placeholders.Count > 0;
        }
    }
}
