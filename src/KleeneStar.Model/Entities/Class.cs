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
    /// Represents a class entity.
    /// </summary>
    public class Class : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the class.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the class.
        /// </summary>
        [WqlText]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the class.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the current state of the class.
        /// </summary>
        [RestConverter<ClassStateConverter>]
        public ClassState State { get; set; }

        /// <summary>
        /// Gets or sets the icon associated with this class.
        /// </summary>
        [RestConverter<RestValueConverterImageIcon>]
        public ImageIcon Icon { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was updated.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the class is abstract.
        /// </summary>
        [RestConverter<RestValueConverterBool>]
        public bool IsAbstract { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the class this class inherits from.
        /// </summary>
        [WqlIgnore]
        public Guid? InheritedId { get; set; }

        /// <summary>
        /// Gets or sets the class this class inherits from.
        /// </summary>
        [JsonIgnore]
        public Class Inherited { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the class is a blueprint: a structure other
        /// workspaces follow.
        /// </summary>
        /// <remarks>
        /// Data structures that several departments share - the incident of every service desk,
        /// the application every workspace references - are defined once in a blueprint class
        /// and provided to the workspaces that follow it, so they stay alike without anybody
        /// copying a field by hand. The flag offers the class as a blueprint; it changes nothing
        /// about the class itself.
        /// </remarks>
        [RestConverter<RestValueConverterBool>]
        public bool IsBlueprint { get; set; }

        /// <summary>
        /// Gets or sets the blueprint class this class follows, or <c>null</c> for a class that
        /// defines its structure alone.
        /// </summary>
        /// <remarks>
        /// A follower receives the blueprint's fields, statuses, priorities and workflows as
        /// managed copies (<see cref="IBlueprintManaged"/>), kept in step whenever the blueprint
        /// changes. What it shows and how it works stays its own: views, boards, forms, filters,
        /// templates and additional local fields.
        /// </remarks>
        [WqlIgnore]
        public Guid? BlueprintId { get; set; }

        /// <summary>
        /// Gets or sets the blueprint class this class follows.
        /// </summary>
        [JsonIgnore]
        public Class Blueprint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the class is sealed.
        /// </summary>
        [RestConverter<RestValueConverterBool>]
        public bool Sealed { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the parent class.
        /// </summary>
        [WqlIgnore]
        public Guid? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the parent class.
        /// </summary>
        [JsonIgnore]
        public Class Parent { get; set; }

        /// <summary>
        /// Gets or sets the access modifier controlling the visibility of this class.
        /// </summary>
        [RestConverter<AccessModifierConverter>]
        public AccessModifier AccessModifier { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the class is exposed in the customer
        /// portal as a request type. Portal-visible classes appear in the portal's
        /// request-type catalog; their objects surface as portal issues.
        /// </summary>
        [RestConverter<RestValueConverterBool>]
        public bool PortalVisible { get; set; }

        /// <summary>
        /// Gets or sets the object-kind key of the class, e.g.
        /// <see cref="ObjectKind.Document"/>, <see cref="ObjectKind.Blog"/>, or
        /// <see cref="ObjectKind.Issue"/>. The class is the single source of the kind:
        /// every object of the class carries this kind (stamped onto
        /// <see cref="Object.Kind"/> on create and update), which decides in which kind
        /// overview the objects appear. The set of kinds is open — add-ons may
        /// introduce further keys. Defaults to <see cref="ObjectKind.Default"/>.
        /// </summary>
        public string Kind { get; set; } = ObjectKind.Default;

        /// <summary>
        /// Gets or sets the renderer key of the class, e.g.
        /// <see cref="ObjectRenderer.Prose"/> or <see cref="ObjectRenderer.Form"/>. Where
        /// <see cref="Kind"/> decides in which overview the objects of the class appear,
        /// the renderer decides how a single one of them is read and written: as prose in
        /// the WYSIWYG editor, or through the structured input mask the class's forms
        /// describe. The set of renderers is open per kind — plugins may contribute
        /// further ones.
        /// </summary>
        /// <remarks>
        /// <see langword="null"/> means "follow the kind": the renderer the kind
        /// descriptor names as its default is used, so a class that was never configured
        /// keeps behaving the way its kind always has, and follows along when the kind is
        /// changed. Unlike <see cref="Kind"/>, the renderer is <em>not</em> stamped onto
        /// the objects of the class — it is presentation, not data, and is read live from
        /// the class on every request.
        /// </remarks>
        public string Renderer { get; set; }

        /// <summary>
        /// Gets or sets the collection of classes allowed as children of this class.
        /// </summary>
        [JsonIgnore]
        public List<Class> AllowedChildren { get; set; } = [];

        /// <summary>
        /// Gets the identifiers selected for the allowed child classes.
        /// </summary>
        [NotMapped]
        [IndexIgnore]
        [RestConverter<GuidListConverter>]
        [WqlIgnore]
        public List<Guid> AllowedChildIds => AllowedChildren.Select(x => x.Id).ToList();

        /// <summary>
        /// Gets or sets the unique identifier of the workspace associated with this class.
        /// </summary>
        [WqlIgnore]
        public Guid WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets the workspace associated with the current class.
        /// </summary>
        public Workspace Workspace { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Class()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the 
        /// specified unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier to assign to the class.
        /// </param>
        public Class(Guid id)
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
