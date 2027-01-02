using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// An organization: a circle of tenants, groups and single accounts. An account belongs
    /// to it when it is named, when its tenant is, or when one of its groups is. It also names
    /// who is responsible for its members (<see cref="Responsibilities"/>).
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
        /// Gets or sets what the organization is called in the fields of objects beside its
        /// name, for example its cost centers and budget items.
        /// </summary>
        public List<string> Codes { get; set; } = [];

        /// <summary>
        /// Gets or sets who carries which function in the organization.
        /// </summary>
        public List<OrganizationResponsibility> Responsibilities { get; set; } = [];

        /// <summary>
        /// Gets who belongs to the organization as one text, which the audit log compares: the
        /// members decide whose approver somebody is.
        /// </summary>
        [NotMapped]
        public string MemberRecord => TenantIds.Count + GroupIds.Count + IdentityIds.Count == 0
            ? null
            : JsonSerializer.Serialize(new { Tenants = TenantIds, Groups = GroupIds, Identities = IdentityIds });

        /// <summary>
        /// Gets who carries which function as one text, which the audit log compares.
        /// </summary>
        [NotMapped]
        public string ResponsibilityRecord => Responsibilities.Count == 0 ? null : JsonSerializer.Serialize(Responsibilities);

        /// <summary>
        /// Gets the codes as one text, which the audit log compares.
        /// </summary>
        [NotMapped]
        public string CodeRecord => Codes.Count == 0 ? null : string.Join("; ", Codes);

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
