using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The unpublished working copy of the structure of a <see cref="Form"/>. The form editor
    /// writes into this row after every change, and the structure the masks are built from is
    /// only replaced when the administrator publishes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// There is at most <b>one draft per form</b> (a unique index on <see cref="FormId"/>), shared
    /// by everyone editing the form: two administrators work on the same draft, and
    /// <see cref="Revision"/> tells their saves apart, so neither overwrites the other unnoticed.
    /// <see cref="UpdaterId"/> records who wrote last, not who owns the draft.
    /// </para>
    /// <para>
    /// The structure is kept as the editor sent it (<see cref="Content"/>, JSON), because it is
    /// what the editor opens on again; it is translated into tabs and elements only when it is
    /// published, which deletes the row in the same transaction.
    /// </para>
    /// </remarks>
    public class FormDraft : IEntity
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
        /// Gets or sets the unique identifier of the form the draft belongs to.
        /// </summary>
        [WqlIgnore]
        public Guid FormId { get; set; }

        /// <summary>
        /// Gets or sets the form the draft belongs to.
        /// </summary>
        [JsonIgnore]
        public Form Form { get; set; }

        /// <summary>
        /// Gets or sets the drafted structure as the editor sent it (JSON).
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
        public FormDraft()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Initializes a new instance of the class with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier to assign to the draft.</param>
        public FormDraft(Guid id)
        {
            Id = id;
        }
    }
}
