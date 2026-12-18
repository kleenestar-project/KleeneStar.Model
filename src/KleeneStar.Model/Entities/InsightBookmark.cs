using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents the personal mark an identity sets on an insight: whether the identity has
    /// marked it as a favorite. A composite unique index on (<see cref="OwnerId"/>, <see cref="InsightId"/>)
    /// enforces one bookmark per identity per insight.
    /// </summary>
    /// <remarks>
    /// The bookmark backs the favorite toggles of the insights menu in the header, the way a
    /// <see cref="WorkspaceBookmark"/> backs those of the workspace menu: the favorite insights are
    /// listed first. A row exists once the identity has marked the insight as a favorite; taking the favorite mark away
    /// keeps the row with <see cref="Favorite"/> cleared.
    /// </remarks>
    public class InsightBookmark : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the bookmark.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the identity that owns this bookmark.
        /// Bookmarks are personal: each identity only sees its own.
        /// </summary>
        [WqlIgnore]
        public Guid OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the owning identity.
        /// </summary>
        [IndexIgnore]
        [JsonIgnore]
        public Identity Owner { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the bookmarked insight.
        /// </summary>
        [WqlIgnore]
        public Guid InsightId { get; set; }

        /// <summary>
        /// Gets or sets the bookmarked insight.
        /// </summary>
        [IndexIgnore]
        [JsonIgnore]
        public Insight Insight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the owner has marked the insight as a favorite.
        /// </summary>
        public bool Favorite { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the bookmark was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the bookmark was last written.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public InsightBookmark()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the bookmark.</param>
        public InsightBookmark(Guid id)
        {
            Id = id;
        }
    }
}
