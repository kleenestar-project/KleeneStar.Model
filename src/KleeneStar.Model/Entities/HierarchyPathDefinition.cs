using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The folders of a hierarchy path, each with its levels, as stored in
    /// <see cref="HierarchyPath.Levels"/> and edited in the path dialog.
    /// </summary>
    /// <remarks>
    /// A path holds one or more <b>folders</b>. With one folder the table shows the tree its levels
    /// build directly; with several, each folder is a row of its own at the top, named as the
    /// folder, holding its tree. The document is read tolerantly: a stored path outlives the rules
    /// and relation types it names, so unreadable JSON yields an empty path rather than an error,
    /// and unknown members are left out. A document written before folders existed - the levels at
    /// the top, or the bare list of levels the editor once posted - is read as one folder. What a
    /// rule key means is decided by the rule catalog of the core, not here.
    /// </remarks>
    public sealed class HierarchyPathDefinition
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// Gets or sets the folders, in the order the table lists them.
        /// </summary>
        public List<HierarchyPathFolder> Folders { get; set; } = [];

        /// <summary>
        /// Gets or sets the levels of a document written before folders existed; reading folds
        /// them into one folder, and they are never written.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("levels")]
        private List<HierarchyPathLevel> FormerLevels { get; set; }

        /// <summary>
        /// Creates a path of one folder.
        /// </summary>
        /// <param name="levels">The levels of the folder, outermost first.</param>
        /// <returns>The definition.</returns>
        public static HierarchyPathDefinition Of(params HierarchyPathLevel[] levels)
        {
            return new HierarchyPathDefinition { Folders = [new HierarchyPathFolder { Levels = [.. levels] }] };
        }

        /// <summary>
        /// Reads a stored document.
        /// </summary>
        /// <param name="json">The JSON, or blank.</param>
        /// <returns>The definition; an empty one when the document is blank or unreadable.</returns>
        public static HierarchyPathDefinition Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new HierarchyPathDefinition();
            }

            try
            {
                var trimmed = json.TrimStart();

                // the editor once posted the bare list of levels; the stored document wraps it
                var definition = trimmed.StartsWith('[')
                    ? Of([.. JsonSerializer.Deserialize<List<HierarchyPathLevel>>(json, _options) ?? []])
                    : JsonSerializer.Deserialize<HierarchyPathDefinition>(json, _options) ?? new HierarchyPathDefinition();

                return definition.Normalize();
            }
            catch (JsonException)
            {
                return new HierarchyPathDefinition();
            }
            catch (NotSupportedException)
            {
                return new HierarchyPathDefinition();
            }
        }

        /// <summary>
        /// Writes the document as it is stored.
        /// </summary>
        /// <returns>The JSON.</returns>
        public string ToJson()
        {
            return JsonSerializer.Serialize(Normalize(), _options);
        }

        /// <summary>
        /// Drops what carries no meaning - missing folders and levels, rules without a key, blank
        /// relation types - and folds the levels of a former document into one folder, so the
        /// rest of the system reads a clean document.
        /// </summary>
        /// <returns>The current instance.</returns>
        public HierarchyPathDefinition Normalize()
        {
            var folders = (Folders ?? []).Where(x => x is not null).ToList();

            if (folders.Count == 0 && FormerLevels is { Count: > 0 })
            {
                folders.Add(new HierarchyPathFolder { Levels = FormerLevels });
            }

            FormerLevels = null;
            Folders = [.. folders.Select(x => x.Normalize())];

            return this;
        }
    }

    /// <summary>
    /// A folder of a hierarchy path: a name, the levels building its tree and the one filter
    /// narrowing it.
    /// </summary>
    public sealed class HierarchyPathFolder
    {
        /// <summary>
        /// Gets or sets the name the table shows the folder by when the path has several; null
        /// for a folder the path holds alone.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the levels, outermost first.
        /// </summary>
        public List<HierarchyPathLevel> Levels { get; set; } = [];

        /// <summary>
        /// Gets or sets the WQL expression narrowing the rows of every level of the folder, or
        /// null.
        /// </summary>
        public string Wql { get; set; }

        /// <summary>
        /// Trims the name and the filter, drops missing levels and folds the filters levels
        /// once carried into the filter of the folder, joined by <c>and</c>.
        /// </summary>
        /// <returns>The current instance.</returns>
        internal HierarchyPathFolder Normalize()
        {
            Name = string.IsNullOrWhiteSpace(Name) ? null : Name.Trim();
            Levels = [.. (Levels ?? [])
                .Where(x => x is not null)
                .Select(x => x.Normalize())];

            var filters = new List<string>();

            if (!string.IsNullOrWhiteSpace(Wql))
            {
                filters.Add(Wql.Trim());
            }

            foreach (var level in Levels)
            {
                if (!string.IsNullOrWhiteSpace(level.FormerWql) && !filters.Contains(level.FormerWql.Trim()))
                {
                    filters.Add(level.FormerWql.Trim());
                }

                level.FormerWql = null;
            }

            Wql = filters.Count switch
            {
                0 => null,
                1 => filters[0],
                _ => string.Join(" and ", filters.Select(x => $"({x})"))
            };

            return this;
        }
    }

    /// <summary>
    /// One level of a hierarchy path: its entries - the rules whose results form the level,
    /// merged, and the groupings arranging them. The filter belongs to the folder.
    /// </summary>
    public sealed class HierarchyPathLevel
    {
        /// <summary>
        /// Gets or sets the entries of the level, in the order they were added. Several rules let
        /// one level hold different kinds of rows, for example the sub-classes and the objects of
        /// a class side by side; the same rule may appear twice with other settings (two link
        /// entries following different relation types). A grouping entry
        /// (<see cref="HierarchyPathRule.GroupKey"/>) arranges the object rows of the level below
        /// a row per value of a column; several nest in their order.
        /// </summary>
        public List<HierarchyPathRule> Rules { get; set; } = [];

        /// <summary>
        /// Gets or sets the filter a level carried before a folder had one; reading folds it into
        /// the filter of the folder, and it is never written.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("wql")]
        internal string FormerWql { get; set; }

        /// <summary>
        /// Drops rules without a key.
        /// </summary>
        /// <returns>The current instance.</returns>
        internal HierarchyPathLevel Normalize()
        {
            Rules = [.. (Rules ?? [])
                .Where(x => x is not null && !string.IsNullOrWhiteSpace(x.Key))
                .Select(x => x.Normalize())];

            return this;
        }
    }

    /// <summary>
    /// One entry of a level: a relationship of the data model that yields the rows below a row of
    /// the level above, or a grouping (<see cref="GroupKey"/>), with the settings it takes.
    /// </summary>
    public sealed class HierarchyPathRule
    {
        /// <summary>
        /// The key of the grouping entry, which is no relationship of the rule catalog: it
        /// arranges the object rows of its level below a row per value of <see cref="Field"/>.
        /// </summary>
        public const string GroupKey = "group";

        /// <summary>
        /// The direction that follows a link from its source to its target.
        /// </summary>
        public const string Outgoing = "outgoing";

        /// <summary>
        /// The direction that follows a link from its target back to its source.
        /// </summary>
        public const string Incoming = "incoming";

        /// <summary>
        /// Gets or sets the key of the rule in the rule catalog, for example <c>objecthierarchy</c>.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the relation types a link rule follows; empty follows every type.
        /// </summary>
        public List<string> RelationTypes { get; set; }

        /// <summary>
        /// Gets or sets the direction a link rule follows: <see cref="Outgoing"/> or
        /// <see cref="Incoming"/>.
        /// </summary>
        public string Direction { get; set; }

        /// <summary>
        /// Gets or sets whether the rule unfolds its whole tree within its level - the folder
        /// tree, the derived classes, the sub-objects, a chain of links - rather than going one
        /// step down.
        /// </summary>
        public bool Recursive { get; set; }

        /// <summary>
        /// Gets or sets the column a grouping entry groups by: the id of a column of the table,
        /// for example <c>assignee</c> or <c>field:status</c>. Null for every other entry.
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// Gets whether the entry is a grouping rather than a relationship.
        /// </summary>
        [JsonIgnore]
        public bool IsGroup => string.Equals(Key, GroupKey, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Gets whether the rule follows links backwards.
        /// </summary>
        [JsonIgnore]
        public bool IsIncoming => string.Equals(Direction, Incoming, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Trims the key and the column and drops blank relation types.
        /// </summary>
        /// <returns>The current instance.</returns>
        internal HierarchyPathRule Normalize()
        {
            Key = Key?.Trim().ToLowerInvariant();

            var types = (RelationTypes ?? [])
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            RelationTypes = types.Count == 0 ? null : types;
            Direction = IsIncoming ? Incoming : string.IsNullOrWhiteSpace(Direction) ? null : Outgoing;
            Field = string.IsNullOrWhiteSpace(Field) ? null : Field.Trim().ToLowerInvariant();

            return this;
        }
    }
}
