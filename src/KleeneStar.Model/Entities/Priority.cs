using KleeneStar.Model.Converters;
using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebApp.WebAttribute;
using WebExpress.WebIndex.WebAttribute;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents a priority entity.
    /// </summary>
    public class Priority : IEntity, IBlueprintManaged
    {
        /// <summary>
        /// Gets or sets the blueprint element this one is a copy of, or <c>null</c> for one
        /// defined locally. A copy is kept in step by the blueprint synchronization and is not
        /// changed locally.
        /// </summary>
        [WqlIgnore]
        public Guid? BlueprintSourceId { get; set; }

        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the priority.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the priority.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the priority.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the current state of the priority.
        /// </summary>
        [RestConverter<PriorityStateConverter>]
        public PriorityState State { get; set; }

        /// <summary>
        /// Gets or sets the display order of the priority within its class.
        /// Lower values appear first; values are dense but not required to be contiguous.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Gets or sets the icon associated with this priority.
        /// </summary>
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
        /// Gets or sets the unique identifier of the class associated with this priority.
        /// </summary>
        [WqlIgnore]
        public Guid ClassId { get; set; }

        /// <summary>
        /// Gets or sets the class associated with the current priority.
        /// </summary>
        public Class Class { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Priority()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the 
        /// specified unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier to assign to the priority.
        /// </param>
        public Priority(Guid id)
        {
            Id = id;
        }
    }
}
