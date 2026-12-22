using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents the personal mark an identity sets on an rule: whether the identity has
    /// marked it as a favorite. A composite unique index on (<see cref="OwnerId"/>, <see cref="RuleId"/>)
    /// enforces one bookmark per identity per rule.
    /// </summary>
    /// <remarks>
    /// The bookmark backs the favorite toggles of the rules menu in the header, the way a
    /// <see cref="WorkspaceBookmark"/> backs those of the workspace menu: the favorite rules are
    /// listed first. A row exists once the identity has marked the rule as a favorite; taking the favorite mark away
    /// keeps the row with <see cref="Favorite"/> cleared.
    /// </remarks>
    public class AutomationRuleBookmark : IEntity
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
        /// Gets or sets the unique identifier of the bookmarked rule.
        /// </summary>
        [WqlIgnore]
        public Guid RuleId { get; set; }

        /// <summary>
        /// Gets or sets the bookmarked rule.
        /// </summary>
        [IndexIgnore]
        [JsonIgnore]
        public AutomationRule Rule { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the owner has marked the rule as a favorite.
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
        public AutomationRuleBookmark()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the bookmark.</param>
        public AutomationRuleBookmark(Guid id)
        {
            Id = id;
        }
    }
}
