using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The levels of a hierarchy path, as stored in <see cref="HierarchyPath.Levels"/> and edited
    /// in the path dialog.
    /// </summary>
    /// <remarks>
    /// The document is read tolerantly: a stored path outlives the rules and relation types it
    /// names, so unreadable JSON yields an empty path rather than an error, and unknown members
    /// are left out. What a rule key means is decided by the rule catalog of the core, not here.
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
        /// Gets or sets the levels, outermost first.
        /// </summary>
        public List<HierarchyPathLevel> Levels { get; set; } = [];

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

                // the editor posts the bare list of levels; the stored document wraps it
                var definition = trimmed.StartsWith('[')
                    ? new HierarchyPathDefinition { Levels = JsonSerializer.Deserialize<List<HierarchyPathLevel>>(json, _options) ?? [] }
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
        /// Drops what carries no meaning - missing levels, rules without a key, blank relation
        /// types - so the rest of the system reads a clean document.
        /// </summary>
        /// <returns>The current instance.</returns>
        public HierarchyPathDefinition Normalize()
        {
            Levels = [.. (Levels ?? [])
                .Where(x => x is not null)
                .Select(x => x.Normalize())];

            return this;
        }
    }

    /// <summary>
    /// One level of a hierarchy path: the rules whose results form the level, merged, and the
    /// filter that narrows them.
    /// </summary>
    public sealed class HierarchyPathLevel
    {
        /// <summary>
        /// Gets or sets the rules of the level. Several rules let one level hold different kinds
        /// of rows, for example the sub-classes and the objects of a class side by side.
        /// </summary>
        public List<HierarchyPathRule> Rules { get; set; } = [];

        /// <summary>
        /// Gets or sets the WQL expression that narrows the rows of the level, or null.
        /// </summary>
        public string Wql { get; set; }

        /// <summary>
        /// Drops rules without a key and trims the filter.
        /// </summary>
        /// <returns>The current instance.</returns>
        internal HierarchyPathLevel Normalize()
        {
            Rules = [.. (Rules ?? [])
                .Where(x => x is not null && !string.IsNullOrWhiteSpace(x.Key))
                .Select(x => x.Normalize())];
            Wql = string.IsNullOrWhiteSpace(Wql) ? null : Wql.Trim();

            return this;
        }
    }

    /// <summary>
    /// One rule of a level: a relationship of the data model that yields the rows below a row of
    /// the level above, with the settings that relationship takes.
    /// </summary>
    public sealed class HierarchyPathRule
    {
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
        /// Gets whether the rule follows links backwards.
        /// </summary>
        [JsonIgnore]
        public bool IsIncoming => string.Equals(Direction, Incoming, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Trims the key and drops blank relation types.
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

            return this;
        }
    }
}
