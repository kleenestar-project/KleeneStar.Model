using KleeneStar.Model.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using WebExpress.WebApp.WebAttribute;
using WebExpress.WebApp.WebRestApi.WebExpress.WebApp.WebRestApi;
using WebExpress.WebIndex.WebAttribute;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents a workspace, which serves as a container for related resources and metadata.
    /// </summary>
    public class Workspace : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the workspace.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the key of the workspace.
        /// </summary>
        [ValidateRequired]
        [ValidateMinLength(2)]
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the name of the workspace.
        /// </summary>
        /// <remarks>
        /// The name is what every list, breadcrumb and dropdown addresses the workspace by, so
        /// an unnamed one is not a workspace with a field left blank - it is a row nobody can
        /// find again. The attribute is what makes the create and update endpoints refuse it:
        /// the form marks the field required, but a marked field is only a promise until
        /// something checks it.
        /// </remarks>
        [ValidateRequired]
        [WqlText]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the collection of category names associated with the item.
        /// </summary>
        [RestConverter<CategoryConverter>()]
        public List<Category> Categories { get; set; } = [];

        /// <summary>
        /// Gets or sets the current state of the workspace.
        /// </summary>
        [RestConverter<WorkspaceStateConverter>]
        public WorkspaceState State { get; set; }

        /// <summary>
        /// Gets or sets the description of the workspace.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the icon associated with this workspace.
        /// </summary>
        [RestConverter<RestValueConverterImageIcon>]
        public ImageIcon Icon { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the workspace this workspace inherits from.
        /// </summary>
        /// <remarks>
        /// The selection submits the empty guid for <i>None</i>; the converter stores null for it.
        /// </remarks>
        [RestConverter<OptionalReferenceConverter>]
        [WqlIgnore]
        public Guid? InheritedId { get; set; }

        /// <summary>
        /// Gets or sets the workspace this workspace inherits from.
        /// </summary>
        [JsonIgnore]
        public Workspace Inherited { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the document shown as the home page of the
        /// workspace, or <c>null</c> when nobody has chosen one.
        /// </summary>
        /// <remarks>
        /// It is a choice, not a rule: unset, the document overview falls back to the first root
        /// of the page tree, which is an accident of alphabetical order and was the only
        /// behaviour there used to be. A workspace whose chosen document has since been deleted
        /// or moved to another workspace falls back the same way rather than showing nothing -
        /// the id is not a foreign key with a cascade, because a home page is a piece of
        /// presentation and deleting a document must not be blocked by it.
        /// </remarks>
        [WqlIgnore]
        public Guid? HomeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the workspace is sealed
        /// and cannot be inherited or structurally modified.
        /// </summary>
        public bool Sealed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the workspace is abstract: a base that
        /// workspaces of the same kind inherit their classes from, holding no objects of its own.
        /// </summary>
        /// <remarks>
        /// Only the documents the workspace sets itself up with (its home page and the opening
        /// post of its template) are written into it. An abstract workspace cannot be sealed,
        /// because a base nobody may inherit from has no purpose.
        /// </remarks>
        public bool Abstract { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the account this workspace is the personal workspace
        /// of, or <c>null</c> for a shared workspace.
        /// </summary>
        /// <remarks>
        /// An account has at most one personal workspace. Its owner administers it without a
        /// grant (<c>PermissionManager</c>), and a removed account leaves it behind as an
        /// ordinary workspace. The value is set when the personal workspace is created and is
        /// never taken from a payload: the workspace endpoint detaches it, so nobody can claim
        /// a workspace or hand one to somebody else.
        /// </remarks>
        [WqlIgnore]
        public Guid? OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the account this workspace is the personal workspace of.
        /// </summary>
        [JsonIgnore]
        [IndexIgnore]
        public Identity Owner { get; set; }

        /// <summary>
        /// Gets a value indicating whether this is the personal workspace of an account.
        /// </summary>
        [NotMapped]
        [IndexIgnore]
        public bool Personal => OwnerId.HasValue;

        /// <summary>
        /// Gets or sets the identifier of the account that created the workspace, or null when
        /// nobody is recorded (created by the system, before the column existed, or by a
        /// removed account).
        /// </summary>
        /// <remarks>
        /// The creator owns the workspace: like the owner of a personal workspace, they
        /// administer it and everything in it without a grant (<c>PermissionManager</c>), and
        /// the permission dialogs show them as a locked row. Unlike <see cref="OwnerId"/> it
        /// does not make the workspace personal. Set by the workspace endpoint on create and
        /// copy, never taken from a payload.
        /// </remarks>
        [WqlIgnore]
        public Guid? CreatorId { get; set; }

        /// <summary>
        /// Gets or sets the account that created the workspace.
        /// </summary>
        [JsonIgnore]
        [IndexIgnore]
        public Identity Creator { get; set; }

        /// <summary>
        /// Gets or sets the access modifier controlling the visibility and accessibility of this workspace.
        /// </summary>
        [RestConverter<WorkspaceAccessModifierConverter>]
        public WorkspaceAccessModifier AccessModifier { get; set; }

        /// <summary>
        /// Gets or sets the collection of tenants associated with this workspace.
        /// </summary>
        [JsonIgnore]
        public List<Tenant> Tenants { get; set; } = [];

        /// <summary>
        /// Gets the identifiers of the tenants associated with this workspace.
        /// </summary>
        /// <remarks>
        /// The value the tenant selection of the workspace dialogs reads. It is a projection of
        /// <see cref="Tenants"/> and has no column; the workspace endpoint maps a submitted list
        /// onto <see cref="Tenants"/>.
        /// </remarks>
        [NotMapped]
        [IndexIgnore]
        [RestConverter<GuidListConverter>]
        [WqlIgnore]
        public List<Guid> TenantIds => Tenants?.Select(x => x.Id).ToList() ?? [];

        /// <summary>
        /// Gets or sets the collection of classes associated with this workspace.
        /// </summary>
        [JsonIgnore]
        public List<Class> Classes { get; set; } = [];

        /// <summary>
        /// Gets or sets the collection of objects associated with this workspace.
        /// </summary>
        [JsonIgnore]
        public List<Object> Objects { get; set; } = [];

        /// <summary>
        /// Gets or sets the date and time when the entity was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was updated.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Workspace()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the 
        /// specified unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier to assign to the workspace.
        /// </param>
        public Workspace(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Returns the name, which a WQL condition on a reference to this record compares
        /// (<see cref="WqlTextAttribute"/>).
        /// </summary>
        /// <returns>The name.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
