using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// One execution of an automation rule for one object, kept in a persistent queue.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Persistent.</b> An event that matches a rule is written down as a job before anything
    /// is done about it, so a host that goes down between the event and its consequence does the
    /// work after the restart instead of losing it.
    /// </para>
    /// <para>
    /// <b>Deduplicated.</b> <see cref="Deduplication"/> is unique: an event delivered twice - a
    /// replayed message, a retried webhook, a scheduler run that overlaps the previous one -
    /// finds the job of the first delivery and adds none.
    /// </para>
    /// <para>
    /// <b>Leased.</b> A worker claims a job for a while (<see cref="LockedUntil"/>) under the
    /// optimistic concurrency of <see cref="Version"/>, so two workers - two replicas of a
    /// cluster - never run the same job, and a job whose worker died is claimed again once the
    /// lease ran out. <see cref="CompletedActions"/> records the actions already done, so a
    /// resumed job continues after the last one rather than repeating them.
    /// </para>
    /// <para>
    /// <b>Retried, then parked.</b> A failing job is retried with a growing delay; after the last
    /// attempt it is <see cref="AutomationJobState.Failed"/> and waits for somebody to look at
    /// <see cref="LastError"/> and run it again by hand.
    /// </para>
    /// </remarks>
    public class AutomationJob : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the job.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the rule the job executes.
        /// </summary>
        [WqlIgnore]
        public Guid RuleId { get; set; }

        /// <summary>
        /// Gets or sets the object the job acts on.
        /// </summary>
        [WqlIgnore]
        public Guid ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the trigger that caused the job.
        /// </summary>
        public string Trigger { get; set; }

        /// <summary>
        /// Gets or sets the key that identifies the event the job answers. Unique.
        /// </summary>
        public string Deduplication { get; set; }

        /// <summary>
        /// Gets or sets how deep in a chain of automation the job stands: zero for an event a
        /// person caused, one for an event a rule caused, and so on.
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// Gets or sets where the job stands.
        /// </summary>
        public AutomationJobState State { get; set; }

        /// <summary>
        /// Gets or sets how often the job was run.
        /// </summary>
        public int Attempts { get; set; }

        /// <summary>
        /// Gets or sets how many of the job's actions (<see cref="Actions"/>) are done.
        /// </summary>
        public int CompletedActions { get; set; }

        /// <summary>
        /// Gets or sets the script the job runs, frozen from its rule when the job was queued.
        /// </summary>
        /// <remarks>
        /// <see cref="CompletedActions"/> counts lines of this text. Read from the rule on every
        /// attempt instead, a rule edited between a failed attempt and its retry would shift the
        /// lines under the counter: a removed first line would let the retry skip the action that
        /// had failed and report success. <c>null</c> for a job queued before the column existed.
        /// </remarks>
        public string Actions { get; set; }

        /// <summary>
        /// Gets or sets the workspace the object was in when the job was queued - the
        /// workspace whose automation page lists the job, also for a rule inherited from a base
        /// workspace. <c>null</c> for a job queued before the column existed.
        /// </summary>
        [WqlIgnore]
        public Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets what the event said when it happened, as JSON: the trigger, its subjects,
        /// the actor and the event's data (the changed values, the target state, the comment, an
        /// integration's payload). The flow reads it as <c>trigger</c>, <c>changes</c> and
        /// friends, so a retry sees the event as it was, not as the object is now.
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// Gets or sets the journal of the flow as JSON: per statement already decided or done,
        /// its outcome - the branch an <c>if</c> took, the items a loop runs over, the value a
        /// variable was bound to, an action finished.
        /// </summary>
        /// <remarks>
        /// A resumed job replays the journal instead of evaluating again, so it takes the same
        /// branches over the same items and continues with the first statement not yet done -
        /// even though its own actions have changed the object since.
        /// </remarks>
        public string Journal { get; set; }

        /// <summary>
        /// Gets or sets the earliest time the job is run (again).
        /// </summary>
        public DateTime NextAttempt { get; set; }

        /// <summary>
        /// Gets or sets the worker holding the job, or <c>null</c>.
        /// </summary>
        public string LockedBy { get; set; }

        /// <summary>
        /// Gets or sets until when the worker holds the job, or <c>null</c>.
        /// </summary>
        public DateTime? LockedUntil { get; set; }

        /// <summary>
        /// Gets or sets the error of the last attempt, or <c>null</c>.
        /// </summary>
        public string LastError { get; set; }

        /// <summary>
        /// Gets or sets the concurrency stamp a claim compares and renews.
        /// </summary>
        public Guid Version { get; set; }

        /// <summary>
        /// Gets or sets the date and time the job was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time the job last changed.
        /// </summary>
        public DateTime Updated { get; set; }
    }

    /// <summary>
    /// Where an <see cref="AutomationJob"/> stands. Persisted as the ordinal; new members are appended.
    /// </summary>
    public enum AutomationJobState
    {
        /// <summary>The job waits for its next attempt.</summary>
        Pending,

        /// <summary>A worker holds the job.</summary>
        Running,

        /// <summary>Every action is done.</summary>
        Succeeded,

        /// <summary>The last attempt failed; the job waits to be run again by hand.</summary>
        Failed,

        /// <summary>The job was dropped: its rule or object is gone, or its condition no longer holds.</summary>
        Skipped
    }
}
