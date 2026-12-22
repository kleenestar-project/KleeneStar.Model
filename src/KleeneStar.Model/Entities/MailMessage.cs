using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The state of an outgoing mail in the outbox.
    /// </summary>
    public enum MailMessageState
    {
        /// <summary>
        /// Waiting to be sent: new, or due again after a failed attempt.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Handed to the mail server.
        /// </summary>
        Sent = 1,

        /// <summary>
        /// Given up after the last attempt, or refused by the mail server for good.
        /// </summary>
        Failed = 2
    }

    /// <summary>
    /// An outgoing mail of the outbox the mail plugin sends from: written in the transaction of
    /// whatever wanted it sent, sent by the worker, tried again when the mail server is not
    /// reachable.
    /// </summary>
    /// <remarks>
    /// The outbox decouples the writer from the mail server: an automation action, for one,
    /// records the mail and is done, and a server that is down delays the mail rather than
    /// failing the action. <see cref="Key"/> makes the recording idempotent - a job that runs
    /// an action again after a crash finds the mail it wrote before. A worker claims a mail for a
    /// while (<see cref="LockedUntil"/>) under the optimistic concurrency of
    /// <see cref="Version"/> before it sends it, so two replicas never send the same one.
    /// </remarks>
    public class MailMessage : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the mail.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets what makes the mail unique to its writer - for an automation action the
        /// idempotency key of the action - or <c>null</c> for a mail that may be written twice.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the recipients: addresses separated by commas.
        /// </summary>
        public string Recipients { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the body as plain text.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Gets or sets who wrote the mail: <c>automation</c>, <c>test</c> or a plugin's word.
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the workspace the mail was written for, or <c>null</c>.
        /// </summary>
        [WqlIgnore]
        public Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets the object the mail is about, or <c>null</c>.
        /// </summary>
        [WqlIgnore]
        public Guid? ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        public MailMessageState State { get; set; }

        /// <summary>
        /// Gets or sets how often sending was tried.
        /// </summary>
        public int Attempts { get; set; }

        /// <summary>
        /// Gets or sets when the mail is due (UTC).
        /// </summary>
        public DateTime NextAttempt { get; set; }

        /// <summary>
        /// Gets or sets the worker sending the mail, or <c>null</c>.
        /// </summary>
        public string LockedBy { get; set; }

        /// <summary>
        /// Gets or sets until when the worker holds the mail (UTC), or <c>null</c>. A mail whose
        /// worker died is offered again once the time has passed.
        /// </summary>
        public DateTime? LockedUntil { get; set; }

        /// <summary>
        /// Gets or sets the concurrency stamp, renewed with every write.
        /// </summary>
        public Guid Version { get; set; }

        /// <summary>
        /// Gets or sets the problem of the last attempt, or <c>null</c>.
        /// </summary>
        public string LastError { get; set; }

        /// <summary>
        /// Gets or sets when the mail was written (UTC).
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the mail was handed to the mail server (UTC), or <c>null</c>.
        /// </summary>
        public DateTime? Sent { get; set; }
    }
}
