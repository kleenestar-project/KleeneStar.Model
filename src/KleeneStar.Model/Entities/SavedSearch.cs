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
    /// Represents a saved search — a named, reusable query over the object model that its
    /// owner can mark as favorite, run, manage and share with accounts and groups - to view or
    /// to edit - on the Share tab of its dialog. Saved searches back the global
    /// "search over all workspaces" experience: the navigation dropdown lists the most
    /// recently run ones, and the search page sidebar lists all of them (favorites first).
    /// </summary>
    public class SavedSearch : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the saved search.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the display name of the saved search (shown in the dropdown and sidebar).
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the optional long description of the saved search - the prose editor's
        /// versioned document (<c>{"version":1,"doc":…}</c>), so a plain-text surface prints
        /// it through <c>ProseText</c>.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the query expression that is run when the saved search is invoked.
        /// The value is a WQL statement evaluated against the object index (the same syntax
        /// the global object search accepts).
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets the column layout the results table shows this saved search with - the
        /// order, visibility and width of each column, as the JSON the per-user table layouts are
        /// stored in. Null for a saved search that never had one; the table then shows the
        /// reader's own layout.
        /// </summary>
        public string Columns { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the identity that owns this saved search. The owner
        /// may do everything with it; anybody else sees it only once one of its share lists names
        /// them - a saved search nobody shared is private.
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
        /// Gets or sets the accounts, groups and organizations the owner shared the saved search with for
        /// viewing, by id, on the <i>Share</i> tab of its dialog. A listed recipient sees and runs
        /// it; changing it needs the edit list (<see cref="SharedEditWith"/>). The group of
        /// signed-in accounts stands for everyone; empty keeps it to its owner and its editors.
        /// Only the owner changes the list.
        /// </summary>
        [RestConverter<GuidListConverter>]
        [WqlIgnore]
        public List<Guid> SharedWith { get; set; } = [];

        /// <summary>
        /// Gets or sets the accounts, groups and organizations the owner shared the saved search with for
        /// editing, by id, on the <i>Share</i> tab of its dialog. A listed recipient may change
        /// its name, query, description and columns, and - since editing includes viewing - see
        /// and run it. Deleting it and changing either share list stay the owner's.
        /// </summary>
        [RestConverter<GuidListConverter>]
        [WqlIgnore]
        public List<Guid> SharedEditWith { get; set; } = [];

        /// <summary>
        /// Gets or sets a value indicating whether the saved search is a favorite (pinned to
        /// the top of the sidebar) by its owner.
        /// </summary>
        /// <remarks>
        /// Set by the star of the search menu in the header, not by the dialogs. The converter
        /// reads the <c>"on"</c> a ticked checkbox submits.
        /// </remarks>
        [RestConverter<RestValueConverterBool>]
        public bool Favorite { get; set; }

        /// <summary>
        /// Gets or sets the date and time the saved search was last run. Drives the
        /// "recently used" ordering in the navigation dropdown.
        /// </summary>
        public DateTime LastUsed { get; set; }

        /// <summary>
        /// Gets or sets the current state of the saved search.
        /// </summary>
        public SavedSearchState State { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was updated.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public SavedSearch()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the saved search.</param>
        public SavedSearch(Guid id)
        {
            Id = id;
        }
    }
}
