using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// A service portal of the customer portal: a named entry with its own icon, description,
    /// audience and service requests.
    /// </summary>
    public class ServicePortal : IEntity
    {
        /// <summary>
        /// Gets or sets the database key.
        /// </summary>
        [IndexIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the key the portal is addressed by.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description, an editor document.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the icon.
        /// </summary>
        public ImageIcon Icon { get; set; }

        /// <summary>
        /// Gets or sets the picture behind the card of the portal; null for a plain card.
        /// </summary>
        public ImageIcon Background { get; set; }

        /// <summary>
        /// Gets or sets whether the portal is offered.
        /// </summary>
        public bool Active { get; set; } = true;

        /// <summary>
        /// Gets or sets the tenants whose members see the portal; empty restricts nothing.
        /// </summary>
        public List<Guid> TenantIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the groups whose members see the portal; empty restricts nothing.
        /// </summary>
        public List<Guid> GroupIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the document classes whose published articles form the knowledge base
        /// of the portal; empty for a portal without one.
        /// </summary>
        public List<Guid> KnowledgeClassIds { get; set; } = [];

        /// <summary>
        /// Gets or sets when the portal was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the portal was changed last.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public ServicePortal()
        {
            Id = Guid.NewGuid();
        }
    }
}
