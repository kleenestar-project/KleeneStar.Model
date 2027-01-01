using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the intakes, of one workspace or of all, by name.
        /// </summary>
        /// <param name="workspaceId">The workspace, or <c>null</c>.</param>
        /// <returns>The intakes.</returns>
        public static IReadOnlyList<MailInbox> GetMailInboxes(Guid? workspaceId = null)
        {
            using var db = CreateDbContext();

            return [.. db.MailInboxes
                .AsNoTracking()
                .Where(x => workspaceId == null || x.WorkspaceId == workspaceId)
                .OrderBy(x => x.Name)];
        }

        /// <summary>
        /// Returns an intake.
        /// </summary>
        /// <param name="id">The intake.</param>
        /// <returns>The intake, or <c>null</c>.</returns>
        public static MailInbox GetMailInbox(Guid id)
        {
            using var db = CreateDbContext();

            return db.MailInboxes.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// Adds an intake, or writes the stored one with the same id.
        /// </summary>
        /// <param name="inbox">The intake.</param>
        public static void SaveMailInbox(MailInbox inbox)
        {
            ArgumentNullException.ThrowIfNull(inbox);

            using var db = CreateDbContext();

            var stored = db.MailInboxes.FirstOrDefault(x => x.Id == inbox.Id);
            inbox.Updated = DateTime.UtcNow;

            if (stored is null)
            {
                inbox.Created = inbox.Updated;
                db.MailInboxes.Add(inbox);
            }
            else
            {
                stored.ClassId = inbox.ClassId;
                stored.Name = inbox.Name;
                stored.Folder = inbox.Folder;
                stored.Address = inbox.Address;
                stored.Mapping = inbox.Mapping;
                stored.AcceptUnknown = inbox.AcceptUnknown;
                stored.Enabled = inbox.Enabled;
                stored.OwnerId = inbox.OwnerId;
                stored.Updated = inbox.Updated;
            }

            db.SaveChanges();
        }

        /// <summary>
        /// Removes an intake. Its log stays.
        /// </summary>
        /// <param name="id">The intake.</param>
        public static void RemoveMailInbox(Guid id)
        {
            using var db = CreateDbContext();

            if (db.MailInboxes.FirstOrDefault(x => x.Id == id) is { } stored)
            {
                db.MailInboxes.Remove(stored);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Records a fetched mail, once per message id.
        /// </summary>
        /// <param name="mail">The mail.</param>
        /// <returns><see langword="true"/> when it was new.</returns>
        public static bool AddInboundMail(InboundMail mail)
        {
            ArgumentNullException.ThrowIfNull(mail);

            using var db = CreateDbContext();

            if (db.InboundMails.Any(x => x.MessageId == mail.MessageId))
            {
                return false;
            }

            db.InboundMails.Add(mail);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // recorded in parallel; the unique index decided
                using var again = CreateDbContext();

                if (again.InboundMails.Any(x => x.MessageId == mail.MessageId))
                {
                    return false;
                }

                throw;
            }

            return true;
        }

        /// <summary>
        /// Returns an incoming mail with its original.
        /// </summary>
        /// <param name="id">The mail.</param>
        /// <returns>The mail, or <c>null</c>.</returns>
        public static InboundMail GetInboundMail(Guid id)
        {
            using var db = CreateDbContext();

            return db.InboundMails.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// Returns an incoming mail by its message id.
        /// </summary>
        /// <param name="messageId">The message id.</param>
        /// <returns>The mail, or <c>null</c>.</returns>
        public static InboundMail GetInboundMailByMessageId(string messageId)
        {
            using var db = CreateDbContext();

            return db.InboundMails.AsNoTracking().FirstOrDefault(x => x.MessageId == messageId);
        }

        /// <summary>
        /// Returns the ids of the mails due for processing, the oldest first.
        /// </summary>
        /// <param name="now">The current time (UTC).</param>
        /// <param name="limit">The most mails.</param>
        /// <returns>The ids.</returns>
        public static IReadOnlyList<Guid> GetDueInboundMails(DateTime now, int limit)
        {
            using var db = CreateDbContext();

            return [.. db.InboundMails
                .Where(x => x.State == InboundMailState.Pending && x.NextAttempt <= now)
                .OrderBy(x => x.NextAttempt)
                .ThenBy(x => x.RawId)
                .Select(x => x.Id)
                .Take(limit)];
        }

        /// <summary>
        /// Claims a due mail by moving its due time past a lease.
        /// </summary>
        /// <param name="id">The mail.</param>
        /// <param name="now">The current time (UTC).</param>
        /// <param name="lease">How long the claim holds.</param>
        /// <returns>The claimed mail, or <c>null</c>.</returns>
        public static InboundMail ClaimInboundMail(Guid id, DateTime now, TimeSpan lease)
        {
            using var db = CreateDbContext();

            var stored = db.InboundMails.FirstOrDefault(x => x.Id == id);

            if (stored is null || stored.State != InboundMailState.Pending || stored.NextAttempt > now)
            {
                return null;
            }

            stored.NextAttempt = now + lease;
            stored.Version = Guid.NewGuid();

            try
            {
                db.SaveChanges();

                return stored;
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        /// <summary>
        /// Writes the state of an incoming mail, if nobody else wrote it since it was read.
        /// </summary>
        /// <param name="mail">The mail as read or claimed before.</param>
        /// <returns><see langword="true"/> when it was written.</returns>
        public static bool UpdateInboundMail(InboundMail mail)
        {
            ArgumentNullException.ThrowIfNull(mail);

            using var db = CreateDbContext();

            var stored = db.InboundMails.FirstOrDefault(x => x.Id == mail.Id);

            if (stored is null || stored.Version != mail.Version)
            {
                return false;
            }

            stored.State = mail.State;
            stored.Reason = mail.Reason;
            stored.Raw = mail.Raw;
            stored.InboxId = mail.InboxId;
            stored.ObjectId = mail.ObjectId;
            stored.CommentId = mail.CommentId;
            stored.Attempts = mail.Attempts;
            stored.NextAttempt = mail.NextAttempt;
            stored.Version = Guid.NewGuid();

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }

            mail.Version = stored.Version;

            return true;
        }

        /// <summary>
        /// Returns the newest incoming mails without their originals.
        /// </summary>
        /// <param name="inboxIds">Only mails of these intakes, or <c>null</c> for all.</param>
        /// <param name="limit">The most mails.</param>
        /// <returns>The mails, the newest first.</returns>
        public static IReadOnlyList<InboundMail> GetInboundMails(IReadOnlyCollection<Guid> inboxIds, int limit)
        {
            using var db = CreateDbContext();

            var query = db.InboundMails.AsNoTracking();

            if (inboxIds is not null)
            {
                var ids = inboxIds.Select(x => (Guid?)x).ToList();
                query = query.Where(x => ids.Contains(x.InboxId));
            }

            return [.. query
                .OrderByDescending(x => x.Received)
                .ThenByDescending(x => x.RawId)
                .Take(limit)
                .Select(x => new InboundMail
                {
                    Id = x.Id,
                    MessageId = x.MessageId,
                    Sender = x.Sender,
                    Subject = x.Subject,
                    State = x.State,
                    Reason = x.Reason,
                    InboxId = x.InboxId,
                    ObjectId = x.ObjectId,
                    Received = x.Received
                })];
        }

        /// <summary>
        /// Counts the mails a sender sent within a period before another mail.
        /// </summary>
        /// <param name="sender">The sender address.</param>
        /// <param name="since">The start of the period (UTC).</param>
        /// <param name="until">The end of the period (UTC).</param>
        /// <param name="except">The mail being processed, not counted.</param>
        /// <returns>The number of mails.</returns>
        public static int CountInboundMails(string sender, DateTime since, DateTime until, Guid except)
        {
            using var db = CreateDbContext();

            return db.InboundMails.Count(x => x.Sender == sender && x.Received >= since && x.Received <= until && x.Id != except);
        }

        /// <summary>
        /// Removes the finished mails fetched before a point in time.
        /// </summary>
        /// <param name="before">The point in time (UTC).</param>
        /// <returns>How many mails were removed.</returns>
        public static int PruneInboundMails(DateTime before)
        {
            using var db = CreateDbContext();

            var stale = db.InboundMails
                .Where(x => x.State != InboundMailState.Pending && x.Received < before)
                .ToList();

            db.InboundMails.RemoveRange(stale);
            db.SaveChanges();

            return stale.Count;
        }

        /// <summary>
        /// Returns the ids of the accounts with a mail address, ignoring case.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>The account ids.</returns>
        public static IReadOnlyList<Guid> GetIdentityIdsByEmail(string address)
        {
            using var db = CreateDbContext();

            var wanted = (address ?? string.Empty).ToLower();

            return [.. db.Identities.Where(x => x.Email != null && x.Email.ToLower() == wanted).Select(x => x.Id)];
        }
    }
}
