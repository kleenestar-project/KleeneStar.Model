using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The unpublished working copy of a <see cref="Workflow"/>: its states, their positions and
    /// its transitions as the workflow designer saved them. The designer writes into this row
    /// after every change, and the workflow the objects move through is only replaced when the
    /// administrator publishes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// There is at most <b>one draft per workflow</b> (a unique index on <see cref="WorkflowId"/>),
    /// shared by everyone editing the workflow; <see cref="Revision"/> tells their saves apart.
    /// <see cref="UpdaterId"/> records who wrote last, not who owns the draft.
    /// </para>
    /// <para>
    /// The workflow is kept as the designer sent it (<see cref="Content"/>, JSON) and reconciled
    /// with the participations and transitions only when it is published, which deletes the row
    /// in the same transaction.
    /// </para>
    /// </remarks>
    public class WorkflowDraft : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the draft.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the workflow the draft belongs to.
        /// </summary>
        [WqlIgnore]
        public Guid WorkflowId { get; set; }

        /// <summary>
        /// Gets or sets the workflow the draft belongs to.
        /// </summary>
        [JsonIgnore]
        public Workflow Workflow { get; set; }

        /// <summary>
        /// Gets or sets the drafted workflow as the designer sent it (JSON).
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the revision of the draft, which every stored save moves on. A save has
        /// to present the revision it was edited on top of.
        /// </summary>
        public int Revision { get; set; }

        /// <summary>
        /// Gets or sets the date and time the draft was opened.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time of the most recent unpublished change.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the identity that wrote the most recent change,
        /// or <c>null</c> when it was written without an acting identity.
        /// </summary>
        [WqlIgnore]
        public Guid? UpdaterId { get; set; }

        /// <summary>
        /// Gets or sets the identity that wrote the most recent change.
        /// </summary>
        [JsonIgnore]
        public Identity Updater { get; set; }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public WorkflowDraft()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the draft.</param>
        public WorkflowDraft(Guid id)
        {
            Id = id;
        }
    }
}
