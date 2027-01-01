using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// An object shared with a group or an organization, beside the shares with single
    /// accounts (<see cref="ObjectShare"/>). Exactly one of the two targets is set, and who
    /// belongs to it is asked whenever the object is read.
    /// </summary>
    public class ObjectAudienceShare : IEntity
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
        /// Gets or sets when the object was shared.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the shared object.
        /// </summary>
        [WqlIgnore]
        public Guid ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the navigation to the object.
        /// </summary>
        [JsonIgnore]
        public Object Object { get; set; }

        /// <summary>
        /// Gets or sets the group, or null.
        /// </summary>
        [WqlIgnore]
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the organization, or null.
        /// </summary>
        [WqlIgnore]
        public Guid? OrganizationId { get; set; }
    }
}
