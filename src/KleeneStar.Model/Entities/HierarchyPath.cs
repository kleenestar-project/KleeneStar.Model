using KleeneStar.Model.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebApp.WebAttribute;
using WebExpress.WebApp.WebRestApi.WebExpress.WebApp.WebRestApi;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents a hierarchy path an identity defined itself: a chain of levels that turns the
    /// flat result of a table into a tree, offered in the quickhierarchy chip of one view next to
    /// the paths the view ships with.
    /// </summary>
    /// <remarks>
    /// The tree is a view configuration, not a property of the data: the same objects can be
    /// shown below their class folders in one path and along their dependency links in the next.
    /// The levels are kept as one JSON document (<see cref="HierarchyPathDefinition"/>), because
    /// they are read and written as a whole and never queried by their parts. Like a user-defined
    /// quickfilter, a path is bound to a view by <see cref="ViewKey"/> and narrowed by
    /// <see cref="ContextKey"/>, so one workspace's paths do not turn up in every other one.
    /// </remarks>
    public class HierarchyPath : IEntity
    {
        /// <summary>
        /// The prefix that marks a quickhierarchy option id as belonging to a stored path.
        /// </summary>
        /// <remarks>
        /// The quickbar names an option by a single string, so the id has to say on its own
        /// whether it denotes a path the view ships with or one to look up here.
        /// </remarks>
        public const string IdPrefix = "hp_custom_";

        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the path.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the label shown in the quickhierarchy chip.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the view the path belongs to, for example <c>issues</c>.
        /// </summary>
        public string ViewKey { get; set; }

        /// <summary>
        /// Gets or sets the context that narrows the view further, for example the workspace key
        /// of a per-workspace table. Null for views that exist only once.
        /// </summary>
        public string ContextKey { get; set; }

        /// <summary>
        /// Gets or sets the levels of the path as JSON, in the shape of
        /// <see cref="HierarchyPathDefinition"/>.
        /// </summary>
        public string Levels { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the identity that created the path.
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
        /// Gets or sets the accounts, groups and organizations the path is shared with for viewing, by id. Their
        /// members are offered the path in the chip; the built-in group of signed-in accounts
        /// offers it to everyone. Empty keeps the path to its owner and its editors.
        /// </summary>
        [RestConverter<GuidListConverter>]
        public List<Guid> SharedWith { get; set; } = [];

        /// <summary>
        /// Gets or sets the accounts, groups and organizations the path is shared with for editing, by id. They
        /// may change its name and levels, and - since editing includes viewing - are offered it
        /// in the chip as well. Only the owner deletes the path, orders it and changes either
        /// share list.
        /// </summary>
        [RestConverter<GuidListConverter>]
        public List<Guid> SharedEditWith { get; set; } = [];

        /// <summary>
        /// Gets or sets the position of the path among the stored paths of the same view. Lower
        /// values are offered first.
        /// </summary>
        public int Ordinal { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was updated.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Gets the quickhierarchy option id under which the path is offered and reported back.
        /// </summary>
        [IndexIgnore]
        [JsonIgnore]
        public string OptionId => IdPrefix + Id.ToString();

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public HierarchyPath()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the path.</param>
        public HierarchyPath(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Extracts the stored path's id from a quickhierarchy option id.
        /// </summary>
        /// <param name="optionId">The option id reported by the quickbar.</param>
        /// <returns>The id of the stored path, or null when the id does not denote one.</returns>
        public static Guid? ParseOptionId(string optionId)
        {
            if (string.IsNullOrEmpty(optionId) || !optionId.StartsWith(IdPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return Guid.TryParse(optionId[IdPrefix.Length..], out var id) ? id : null;
        }
    }
}
