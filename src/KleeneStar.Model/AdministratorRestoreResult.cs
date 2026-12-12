namespace KleeneStar.Model
{
    /// <summary>
    /// The outcome of <see cref="KleeneStarDbSeeder.RestoreAdministrator"/>.
    /// </summary>
    /// <param name="Restored">
    /// Whether the administrator account was restored; <see langword="false"/> when it is gone
    /// and another account holds its user name, so nothing was changed.
    /// </param>
    /// <param name="Login">
    /// What the restored account signs in with: its user name, or its e-mail address when it
    /// has no user name, since a sign-in accepts either. <see langword="null"/> when it was not
    /// restored, or has neither.
    /// </param>
    public sealed record AdministratorRestoreResult(bool Restored, string Login)
    {
        /// <summary>
        /// The outcome of a recovery refused because another account holds the user name.
        /// </summary>
        public static AdministratorRestoreResult Conflict { get; } = new(false, null);
    }
}
