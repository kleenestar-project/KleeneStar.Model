using KleeneStar.Model.Converters;
using KleeneStar.Model.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using WebExpress.WebApp.WebAttribute;
using WebExpress.WebApp.WebRestApi.WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebIdentity;
using WebExpress.WebIndex.WebAttribute;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents an identity (user account) in the system.
    /// </summary>
    public class Identity : IEntity, IIdentity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the identity.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the display name of the identity.
        /// </summary>
        [WqlText]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address of the identity.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Returns the avatar associated with this identity.
        /// </summary>
        [RestConverter<RestValueConverterImageIcon>]
        public ImageIcon Avatar { get; set; }

        /// <summary>
        /// Gets or sets the identity state (active, locked, disabled, etc.).
        /// </summary>
        [RestConverter<IdentityStateConverter>]
        public IdentityState State { get; set; }

        /// <summary>
        /// Gets or sets the login name of the identity. Unique across the installation and
        /// used in profile URLs and @-mentions, whereas <see cref="Name"/> is the free-form
        /// display name shown in comments.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets whether the address in <see cref="Email"/> has been confirmed by the
        /// user. Drives the verified badge on the account page.
        /// </summary>
        [RestConverter<RestValueConverterBool>]
        public bool EmailVerified { get; set; }

        /// <summary>
        /// Gets or sets the short self-description shown on the profile page. Markdown is
        /// supported by the renderer.
        /// </summary>
        public string Bio { get; set; }

        /// <summary>
        /// Gets or sets the international dialling prefix of <see cref="Phone"/> (e.g. "+49").
        /// Held separately so the profile form can offer it as a selection next to the number.
        /// </summary>
        public string PhoneCountry { get; set; }

        /// <summary>
        /// Gets or sets the phone number without the dialling prefix. Only visible to members
        /// of the identity's own tenant.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the personal web site of the identity (portfolio, blog, ...), stored
        /// without the scheme — the form prepends "https://".
        /// </summary>
        public string Website { get; set; }

        /// <summary>
        /// Gets or sets the free-form location of the identity ("Berlin, Deutschland").
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the job title of the identity inside the tenant.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the culture of the user interface as an ISO code ("de", "en", ...).
        /// <see langword="null"/> falls back to the culture configured for the application.
        /// </summary>
        [RestConverter<LanguageConverter>]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the IANA time zone id used to render dates and times for this identity.
        /// <see langword="null"/> means the time zone is detected automatically.
        /// </summary>
        public string TimeZone { get; set; }

        /// <summary>
        /// Gets or sets the .NET date pattern the identity prefers ("dd.MM.yyyy", "yyyy-MM-dd", ...).
        /// <see langword="null"/> falls back to the pattern of <see cref="Language"/>.
        /// </summary>
        public string DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the first day of the week in calendars and schedules.
        /// </summary>
        [RestConverter<WeekStartConverter>]
        public WeekStart WeekStart { get; set; }

        /// <summary>
        /// Gets or sets the role the identity holds inside its tenant, as set by the workspace
        /// admins ("Workspace-Admin · Klasse Bug"). Free text — the effective permissions come
        /// from the group memberships, not from this label.
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Gets or sets the point in time from which <see cref="Role"/> has been held.
        /// </summary>
        public DateTime? RoleSince { get; set; }

        /// <summary>
        /// Gets or sets the department of the identity inside its tenant ("Engineering · QA").
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the cost center used for internal billing ("CC-4711"). Optional.
        /// </summary>
        public string CostCenter { get; set; }

        /// <summary>
        /// Gets or sets the personnel number of the identity. Only shown to tenant admins.
        /// </summary>
        public string PersonnelNumber { get; set; }

        /// <summary>
        /// Gets or sets the identity that takes over this identity's tickets while it is
        /// absent, or <see langword="null"/> when no deputy has been named.
        /// </summary>
        [WqlIgnore]
        public Guid? DeputyId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for the deputy named by <see cref="DeputyId"/>.
        /// </summary>
        [JsonIgnore]
        public Identity Deputy { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the tenant the identity belongs to.
        /// <see langword="null"/> for operator-side accounts that are not members of
        /// any tenant (the fallback admin identity, integration users). Portal-side
        /// user accounts always carry a tenant id so the
        /// <see cref="KleeneStar.Portal.WebManager.PortalManager"/> can scope
        /// <c>IssueScope.Organization</c> queries to the identity's tenant.
        /// </summary>
        [WqlIgnore]
        public Guid? TenantId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for the tenant the identity belongs
        /// to. <see langword="null"/> for operator-side accounts.
        /// </summary>
        [JsonIgnore]
        public Tenant Tenant { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for group memberships (m:n).
        /// </summary>
        [JsonIgnore]
        public List<IdentityGroupMembership> GroupMemberships { get; set; } = [];

        /// <summary>
        /// Returns the groups associated with this identity.
        /// </summary>
        IEnumerable<IIdentityGroup> IIdentity.Groups => GroupMemberships.Select(x => x.Group);

        /// <summary>
        /// Gets or sets the hashed representation of the user's password, or
        /// <see langword="null"/> when the account has none.
        /// </summary>
        /// <remarks>
        /// Only an internal account (<see cref="AuthenticationSource"/> unset) ever carries one:
        /// the password of an external account lives with the source that authenticates it.
        /// An internal account without a hash cannot sign in with a password until one is set
        /// through a reset link. The format is that of ASP.NET's <c>PasswordHasher</c>, the one
        /// WebExpress's own <c>LocalIdentityProvider</c> verifies, so both read the same column.
        /// </remarks>
        [JsonIgnore]
        [AuditRedacted]
        [WqlIgnore]
        public string PasswordHash { get; set; }

        /// <summary>
        /// Gets or sets the point in time the password was last set, or <see langword="null"/>
        /// when it never was (or the account is external).
        /// </summary>
        public DateTime? PasswordChanged { get; set; }

        /// <summary>
        /// Gets or sets whether the owner has to set a password of their own before the
        /// account can do anything else.
        /// </summary>
        /// <remarks>
        /// Set on the administrator account of a fresh database when its password is one somebody
        /// else knows (the random one printed on the console, or the one an installer put into
        /// the settings). The pages of the core application lead such an account to the
        /// password form of its profile until the owner changed the password there or through a
        /// reset link; either clears it. Written with the credentials, never by an ordinary
        /// update.
        /// </remarks>
        public bool PasswordChangeRequired { get; set; }

        /// <summary>
        /// Gets or sets the key of the authentication source that owns the account's
        /// credentials, or <see langword="null"/> for an internal account whose password this
        /// installation keeps.
        /// </summary>
        /// <remarks>
        /// There is no enum of sources: the key names an entry of the core's
        /// <c>AuthenticationSourceManager</c>, which a plugin extends (OpenID Connect, LDAP, ...).
        /// A key that names no registered source - its plugin was uninstalled - signs nobody in:
        /// unlike a renderer, an authentication source does not fall back to a default, because
        /// the fallback would be the local password check of an account that never had one
        /// here. See <see cref="IdentitySource"/>.
        /// </remarks>
        [RestConverter<AuthenticationSourceConverter>]
        public string AuthenticationSource { get; set; }

        /// <summary>
        /// Gets or sets the identifier the external source knows the account by (the OpenID
        /// Connect subject, an LDAP distinguished name, ...), or <see langword="null"/> for an
        /// internal account - and for an external one that has not signed in yet.
        /// </summary>
        /// <remarks>
        /// Together with <see cref="AuthenticationSource"/> this is the one link between a
        /// stored account and an external sign-in. It is deliberately not the user name or the
        /// e-mail address: those are claims the external directory may hand to anybody, and
        /// matching on them would let an external account take over an internal one.
        /// </remarks>
        public string ExternalSubject { get; set; }

        /// <summary>
        /// Gets or sets the point in time up to which every sign-in and access token of the
        /// account is void, or <see langword="null"/> while none ever had to be.
        /// </summary>
        /// <remarks>
        /// Set when the account is locked or disabled. The listed sessions and tokens are revoked
        /// one by one then; this mark also reaches a sign-in that made no request yet and is
        /// therefore listed nowhere, which would otherwise come back to life with the account.
        /// Written with the credentials, never by an ordinary update.
        /// </remarks>
        [JsonIgnore]
        [AuditIgnore]
        [WqlIgnore]
        public DateTime? CredentialsRevoked { get; set; }

        /// <summary>
        /// Initializes a new instance of the Identity class.
        /// </summary>
        public Identity()
        {
            Id = Guid.NewGuid();
            State = IdentityState.Active;
        }

        /// <summary>
        /// Initializes a new instance of the class with the
        /// specified unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier to assign to the identity.
        /// </param>
        public Identity(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Returns the display name, which a WQL condition on a reference to this record compares
        /// (<see cref="WqlTextAttribute"/>).
        /// </summary>
        /// <returns>The display name.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
