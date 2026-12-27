using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// What became of an incoming mail. Persisted as the ordinal.
    /// </summary>
    public enum InboundMailState
    {
        /// <summary>Waiting to be processed, or due again after a failure.</summary>
        Pending = 0,

        /// <summary>It became an object or a comment.</summary>
        Processed = 1,

        /// <summary>Refused: an unknown sender, a missing permission, a limit.</summary>
        Rejected = 2,

        /// <summary>Left alone on purpose: automatic mail, or no intake takes it.</summary>
        Ignored = 3,

        /// <summary>Given up after the last attempt.</summary>
        Failed = 4
    }

    /// <summary>
    /// An incoming mail: the log of the intake, and until it is processed the original.
    /// </summary>
    public class InboundMail : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the message id of the mail; a mail is taken once.
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the folder the mail was read from.
        /// </summary>
        public string Folder { get; set; }

        /// <summary>
        /// Gets or sets the sender address.
        /// </summary>
        public string Sender { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the original message; dropped once the mail was processed.
        /// </summary>
        [WqlIgnore]
        public byte[] Raw { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        public InboundMailState State { get; set; }

        /// <summary>
        /// Gets or sets why the mail was refused, ignored or failed: a code, see the mail plugin.
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the intake that took the mail, or <c>null</c>.
        /// </summary>
        [WqlIgnore]
        public Guid? InboxId { get; set; }

        /// <summary>
        /// Gets or sets the object the mail created or commented. Chosen before it is written,
        /// so a repeated attempt finds what an earlier one did.
        /// </summary>
        [WqlIgnore]
        public Guid? ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the comment the mail wrote, chosen before it is written.
        /// </summary>
        [WqlIgnore]
        public Guid? CommentId { get; set; }

        /// <summary>
        /// Gets or sets how often processing was tried.
        /// </summary>
        public int Attempts { get; set; }

        /// <summary>
        /// Gets or sets when the mail is due (UTC).
        /// </summary>
        public DateTime NextAttempt { get; set; }

        /// <summary>
        /// Gets or sets the concurrency stamp, renewed with every write.
        /// </summary>
        public Guid Version { get; set; }

        /// <summary>
        /// Gets or sets when the mail was fetched (UTC).
        /// </summary>
        public DateTime Received { get; set; }
    }
}
