using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Remembers which object a row of an import became, so a later run updates it.
    /// </summary>
    public class ImportLink : IEntity
    {
        /// <summary>Gets or sets the database id.</summary>
        [Key]
        public int RawId { get; set; }

        /// <summary>Gets or sets the unique identifier.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Gets or sets the import.</summary>
        public Guid DefinitionId { get; set; }

        /// <summary>Gets or sets the import.</summary>
        [JsonIgnore]
        public ImportDefinition Definition { get; set; }

        /// <summary>Gets or sets the value of the key column.</summary>
        public string ExternalKey { get; set; }

        /// <summary>Gets or sets the object.</summary>
        public Guid ObjectId { get; set; }

        /// <summary>Gets or sets the object.</summary>
        [JsonIgnore]
        public Object Object { get; set; }
    }
}
