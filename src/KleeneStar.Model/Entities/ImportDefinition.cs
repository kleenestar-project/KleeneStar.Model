using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Describes what an import does with the rows of its source.
    /// </summary>
    public enum ImportBehavior
    {
        /// <summary>Unknown rows create objects, known rows update them.</summary>
        CreateAndUpdate,

        /// <summary>Only unknown rows are taken; existing objects are left alone.</summary>
        CreateOnly,

        /// <summary>Only objects an earlier run created are updated.</summary>
        UpdateOnly
    }

    /// <summary>
    /// When an import runs by itself.
    /// </summary>
    public enum ImportScheduleKind
    {
        /// <summary>Only when somebody starts it.</summary>
        Manual,

        /// <summary>Every <see cref="ImportDefinition.IntervalMinutes"/> minutes.</summary>
        Interval,

        /// <summary>Every day at <see cref="ImportDefinition.TimeOfDay"/>.</summary>
        Daily,

        /// <summary>Every week on <see cref="ImportDefinition.Weekday"/> at <see cref="ImportDefinition.TimeOfDay"/>.</summary>
        Weekly
    }

    /// <summary>
    /// An import of a workspace: a source, the class its rows become objects of, the mapping of
    /// columns to attributes and the schedule.
    /// </summary>
    public class ImportDefinition : IEntity
    {
        /// <summary>Gets or sets the database id.</summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>Gets or sets the unique identifier.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the workspace the import writes into.</summary>
        [WqlIgnore]
        public Guid WorkspaceId { get; set; }

        /// <summary>Gets or sets the workspace.</summary>
        [IndexIgnore]
        [JsonIgnore]
        public Workspace Workspace { get; set; }

        /// <summary>Gets or sets the class the rows become objects of.</summary>
        [WqlIgnore]
        public Guid ClassId { get; set; }

        /// <summary>Gets or sets the class.</summary>
        [IndexIgnore]
        [JsonIgnore]
        public Class Class { get; set; }

        /// <summary>Gets or sets the name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the key of the source type.</summary>
        public string SourceType { get; set; }

        /// <summary>Gets or sets the settings of the source as a JSON object of strings.</summary>
        public string Settings { get; set; }

        /// <summary>Gets or sets the mapping as a JSON object, target attribute to column.</summary>
        public string Mapping { get; set; }

        /// <summary>Gets or sets the column that identifies a row across runs.</summary>
        public string KeyColumn { get; set; }

        /// <summary>Gets or sets what the import does with the rows.</summary>
        public ImportBehavior Behavior { get; set; }

        /// <summary>Gets or sets when the import runs by itself.</summary>
        public ImportScheduleKind Schedule { get; set; }

        /// <summary>Gets or sets the minutes between two runs of an interval schedule.</summary>
        public int IntervalMinutes { get; set; } = 60;

        /// <summary>Gets or sets the time of day (HH:mm, server time) of a daily or weekly schedule.</summary>
        public string TimeOfDay { get; set; }

        /// <summary>Gets or sets the day of a weekly schedule.</summary>
        public DayOfWeek Weekday { get; set; } = DayOfWeek.Monday;

        /// <summary>Gets or sets whether the schedule is in force.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Gets or sets the account on whose behalf the import runs.</summary>
        [WqlIgnore]
        public Guid? CreatorId { get; set; }

        /// <summary>Gets or sets the creator.</summary>
        [IndexIgnore]
        [JsonIgnore]
        public Identity Creator { get; set; }

        /// <summary>Gets or sets the creation time (UTC).</summary>
        public DateTime Created { get; set; }

        /// <summary>Gets or sets the time of the last change (UTC).</summary>
        public DateTime Updated { get; set; }

        /// <summary>Gets or sets when the schedule is due next (UTC).</summary>
        public DateTime? NextRun { get; set; }

        /// <summary>Gets or sets until when a run holds the import (UTC).</summary>
        public DateTime? LockedUntil { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public ImportDefinition()
        {
            Id = Guid.NewGuid();
        }
    }
}
