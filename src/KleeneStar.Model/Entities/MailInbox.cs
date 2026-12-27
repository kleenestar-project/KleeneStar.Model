using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// An intake of a workspace for incoming mail: which mails of the mailbox become objects of
    /// which class.
    /// </summary>
    public class MailInbox : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the intake.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the workspace the intake writes into.
        /// </summary>
        [WqlIgnore]
        public Guid WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets the class of the objects a new mail creates.
        /// </summary>
        [WqlIgnore]
        public Guid ClassId { get; set; }

        /// <summary>
        /// Gets or sets the name, unique per workspace.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the folder of the mailbox that is read.
        /// </summary>
        public string Folder { get; set; }

        /// <summary>
        /// Gets or sets the recipient address a mail must name, or <c>null</c> for every mail of
        /// the folder.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the block tree that fills a new object from its mail, or <c>null</c> for
        /// subject and text.
        /// </summary>
        [WqlIgnore]
        public string Mapping { get; set; }

        /// <summary>
        /// Gets or sets whether mails of senders without an account are taken, written by
        /// <see cref="OwnerId"/>.
        /// </summary>
        public bool AcceptUnknown { get; set; }

        /// <summary>
        /// Gets or sets whether the intake takes mail.
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets the account that saved the intake last; it writes for unknown senders.
        /// </summary>
        [WqlIgnore]
        public Guid OwnerId { get; set; }

        /// <summary>
        /// Gets or sets when the intake was created (UTC).
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the intake was changed (UTC).
        /// </summary>
        public DateTime Updated { get; set; }
    }
}
