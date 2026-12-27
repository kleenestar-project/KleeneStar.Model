using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The outcome of a run of an import.
    /// </summary>
    public enum ImportRunStatus
    {
        /// <summary>The run is under way.</summary>
        Running,

        /// <summary>Every row was taken.</summary>
        Succeeded,

        /// <summary>Some rows were refused.</summary>
        PartiallyFailed,

        /// <summary>The run did not get through.</summary>
        Failed
    }

    /// <summary>
    /// The record of one run of an import.
    /// </summary>
    public class ImportRun : IEntity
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

        /// <summary>Gets or sets the start (UTC).</summary>
        public DateTime Started { get; set; }

        /// <summary>Gets or sets the end (UTC).</summary>
        public DateTime? Finished { get; set; }

        /// <summary>Gets or sets the outcome.</summary>
        public ImportRunStatus Status { get; set; }

        /// <summary>Gets or sets whether the schedule started the run.</summary>
        public bool Scheduled { get; set; }

        /// <summary>Gets or sets the number of rows read.</summary>
        public int Read { get; set; }

        /// <summary>Gets or sets the number of objects created.</summary>
        public int CreatedCount { get; set; }

        /// <summary>Gets or sets the number of objects updated.</summary>
        public int UpdatedCount { get; set; }

        /// <summary>Gets or sets the number of rows that changed nothing.</summary>
        public int Unchanged { get; set; }

        /// <summary>Gets or sets the number of rows passed over.</summary>
        public int Skipped { get; set; }

        /// <summary>Gets or sets the number of rows refused.</summary>
        public int Failed { get; set; }

        /// <summary>Gets or sets the messages of the run as JSON.</summary>
        public string Log { get; set; }
    }
}
