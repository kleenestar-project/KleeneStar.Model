using System;
using System.Collections.Generic;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Who carries a function in an organization, for example its head or its budget. It holds
    /// for the members of the organization and of those beneath it that name nobody themselves.
    /// </summary>
    public sealed class OrganizationResponsibility
    {
        /// <summary>
        /// The function every organization knows: whoever leads it.
        /// </summary>
        public const string Head = "head";

        /// <summary>
        /// Gets or sets the function: <see cref="Head"/>, or a name an administrator gave it.
        /// Compared ignoring case.
        /// </summary>
        public string Function { get; set; }

        /// <summary>
        /// Gets or sets the accounts that carry it.
        /// </summary>
        public List<Guid> IdentityIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the groups whose members carry it.
        /// </summary>
        public List<Guid> GroupIds { get; set; } = [];
    }
}
