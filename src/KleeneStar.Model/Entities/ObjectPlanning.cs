using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents the Scrum planning of one object: the sprint it is committed to and its rank
    /// within that sprint or the product backlog.
    /// </summary>
    /// <remarks>
    /// Planning is a concern of the issue kind's Scrum views, not of every object, so it is
    /// kept beside the object rather than on it. An object has at most one row (unique on
    /// <see cref="ObjectId"/>); an object without one sits in the product backlog of its
    /// workspace, unranked, which is the same as a row holding the defaults. The estimate is
    /// no part of the planning: it is a field of the object's class (the first field of the
    /// type <see cref="FieldType.Estimate"/>).
    /// The row goes with its object (cascade); a deleted sprint leaves its rows in the
    /// backlog (set null).
    /// </remarks>
    public class ObjectPlanning : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the planning row.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the planned object.
        /// </summary>
        [WqlIgnore]
        public Guid ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the planned object.
        /// </summary>
        [JsonIgnore]
        public Object Object { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the sprint the object is committed to, or
        /// <c>null</c> when the object sits in the product backlog of its workspace.
        /// </summary>
        [WqlIgnore]
        public Guid? SprintId { get; set; }

        /// <summary>
        /// Gets or sets the sprint the object is committed to.
        /// </summary>
        [JsonIgnore]
        public Sprint Sprint { get; set; }

        /// <summary>
        /// Gets or sets the 1-based ordering rank of the object within its sprint, or - when
        /// <see cref="SprintId"/> is <c>null</c> - within the product backlog of its workspace.
        /// Zero means the object has not been ranked yet.
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public ObjectPlanning()
        {
            Id = Guid.NewGuid();
        }
    }
}
