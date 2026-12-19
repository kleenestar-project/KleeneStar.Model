using Microsoft.Extensions.Configuration;

namespace KleeneStar.Model.Settings
{
    /// <summary>
    /// The settings of the administrator account a fresh database starts with, bound from the
    /// <see cref="Section"/> section of the core plugin's settings
    /// (<c>Plugins:kleenestar.core:Administrator</c>).
    /// </summary>
    /// <remarks>
    /// The values are read at every start but only act at two moments: when the base seed
    /// creates the administrator account (<see cref="InitialPassword"/>,
    /// <see cref="RequirePasswordChange"/>), and while <see cref="RecoverAccess"/> is set. An
    /// installer passes them as environment variables, for example
    /// <c>WEBEXPRESS_Plugins__kleenestar.core__Administrator__InitialPassword</c>.
    /// </remarks>
    public sealed class AdministratorSettings
    {
        /// <summary>
        /// The name of the section, below the plugin's own settings, the settings are read from.
        /// </summary>
        public const string Section = "Administrator";

        /// <summary>
        /// Gets or sets the password the administrator account of a fresh database is created
        /// with, or <see langword="null"/> (blank) for the built-in choice: a random password in
        /// the <c>Release</c> configuration, <c>kleenestar</c> otherwise
        /// (<see cref="KleeneStarDbSeeder.CreateAdministratorPassword"/>).
        /// </summary>
        /// <remarks>
        /// Only read when the account is created; changing it later changes no password. A
        /// configured password is not printed on the console: whoever configured it knows it.
        /// </remarks>
        public string InitialPassword { get; set; }

        /// <summary>
        /// Gets or sets whether the administrator account of a fresh database has to change its
        /// password at the first sign-in (<see cref="Entities.Identity.PasswordChangeRequired"/>),
        /// or <see langword="null"/> for the built-in choice: required in the <c>Release</c>
        /// configuration, not otherwise, so a development database keeps signing in with
        /// <c>kleenestar</c>.
        /// </summary>
        public bool? RequirePasswordChange { get; set; }

        /// <summary>
        /// Gets or sets whether every start recovers the access to the administrator account:
        /// it makes the account active, internal and a member of the administrators group again
        /// (or creates it when it is gone), and prints a one-time link on the console that sets
        /// a new password.
        /// </summary>
        /// <remarks>
        /// The emergency door for an installation nobody can sign in to any more. The current
        /// password keeps working until the link is used, so a start with the setting still on
        /// changes nothing but the open link; remove it once the link was used.
        /// </remarks>
        public bool RecoverAccess { get; set; }

        /// <summary>
        /// Gets whether the administrator account of a fresh database has to change its password
        /// at the first sign-in: the configured <see cref="RequirePasswordChange"/>, or the
        /// built-in choice when none is configured.
        /// </summary>
        public bool EffectiveRequirePasswordChange => RequirePasswordChange ?? KleeneStarDbSeeder.RandomAdministratorPassword;

        /// <summary>
        /// Gets the configured initial password, or <see langword="null"/> when none is
        /// configured (blank counts as none).
        /// </summary>
        public string ConfiguredInitialPassword => string.IsNullOrWhiteSpace(InitialPassword) ? null : InitialPassword;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public AdministratorSettings()
        {
        }

        /// <summary>
        /// Binds the settings from a plugin's settings. A missing section, or one without values,
        /// answers the built-in choices.
        /// </summary>
        /// <param name="pluginSettings">The settings of the plugin, or <see langword="null"/> when the plugin has none.</param>
        /// <returns>The settings. Never null.</returns>
        public static AdministratorSettings From(IConfiguration pluginSettings)
        {
            var settings = new AdministratorSettings();

            pluginSettings?.GetSection(Section).Bind(settings);

            return settings;
        }
    }
}
