using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// An organization: a circle of tenants, groups and single accounts. An account belongs
    /// to it when it is named, when its tenant is, or when one of its groups is.
    /// </summary>
    public class Organization : IEntity
    {
        /// <summary>
        /// Gets or sets the database key.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description, an editor document.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the organization this one belongs to, or null for one at the top. Who
        /// belongs to a sub-organization belongs to every organization above it.
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the tenants whose accounts belong to the organization.
        /// </summary>
        public List<Guid> TenantIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the groups whose members belong to the organization.
        /// </summary>
        public List<Guid> GroupIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the accounts that belong to the organization by name.
        /// </summary>
        public List<Guid> IdentityIds { get; set; } = [];

        /// <summary>
        /// Gets or sets when the organization was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the organization was last changed.
        /// </summary>
        public DateTime Updated { get; set; }
    }
}
