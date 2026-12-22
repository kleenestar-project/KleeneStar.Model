using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// One entry of a job's execution log: a statement of the rule's flow that ran, the object
    /// it ran on and what came of it.
    /// </summary>
    /// <remarks>
    /// The log answers what a job did and why: which branch an <c>if</c> took, how many items a
    /// loop found, which action wrote what, where it failed. It is written together with the
    /// job's journal, in the same transaction, and goes with the job when the job is removed.
    /// </remarks>
    public class AutomationJobStep : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the job the entry belongs to.
        /// </summary>
        [WqlIgnore]
        public Guid JobId { get; set; }

        /// <summary>
        /// Gets or sets where the statement stands in the flow, with the iterations of the loops
        /// around it (<c>s3#2/s5</c>).
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Gets or sets the line of the statement in the rule's flow.
        /// </summary>
        public int Line { get; set; }

        /// <summary>
        /// Gets or sets what ran: the action key, or <c>if</c>, <c>for each</c>, <c>let</c>,
        /// <c>stop</c>.
        /// </summary>
        public string Kind { get; set; }

        /// <summary>
        /// Gets or sets the object the statement ran on, or <c>null</c>.
        /// </summary>
        [WqlIgnore]
        public Guid? ObjectId { get; set; }

        /// <summary>
        /// Gets or sets what came of the statement.
        /// </summary>
        public AutomationStepOutcome Outcome { get; set; }

        /// <summary>
        /// Gets or sets what the statement did or why it did not, readable, or <c>null</c>.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the date and time the statement ran.
        /// </summary>
        public DateTime Created { get; set; }
    }

    /// <summary>
    /// What came of a statement of a flow. Persisted as the ordinal; new members are appended.
    /// </summary>
    public enum AutomationStepOutcome
    {
        /// <summary>The action ran.</summary>
        Done,

        /// <summary>The statement was decided: a branch taken, items found, a value bound.</summary>
        Decided,

        /// <summary>The action did not run: its object left the rule's reach.</summary>
        Skipped,

        /// <summary>The statement failed; the job retries it or is parked.</summary>
        Failed,

        /// <summary>A <c>stop</c> ended the flow.</summary>
        Stopped
    }
}
