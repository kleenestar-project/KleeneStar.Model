namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// How the portal form of a service request treats one field.
    /// </summary>
    public sealed class PortalFieldSetting
    {
        /// <summary>The field is not shown; a preset value applies.</summary>
        public const string Hidden = "hidden";

        /// <summary>The preset value is shown and cannot be changed.</summary>
        public const string ReadOnly = "readonly";

        /// <summary>The requester may fill the field.</summary>
        public const string Optional = "optional";

        /// <summary>The requester has to fill the field.</summary>
        public const string Required = "required";

        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the mode, one of the constants of this class.
        /// </summary>
        public string Mode { get; set; }
    }
}
