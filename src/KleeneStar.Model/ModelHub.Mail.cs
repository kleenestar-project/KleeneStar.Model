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
        /// Records a mail in the outbox, once per key: a mail whose key is already recorded is
        /// not recorded again, and the one recorded before is answered.
        /// </summary>
        /// <param name="message">The mail.</param>
        /// <returns>The mail recorded - the given one, or the one with the same key.</returns>
        public static MailMessage AddMailMessage(MailMessage message)
        {
            ArgumentNullException.ThrowIfNull(message);

            using var db = CreateDbContext();

            if (message.Key is not null && db.MailMessages.AsNoTracking().FirstOrDefault(x => x.Key == message.Key) is { } known)
            {
                return known;
            }

            db.MailMessages.Add(message);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException) when (message.Key is not null)
            {
                // the same mail was recorded in parallel between the check and the write; the
                // unique index decided, and the other one stands
                using var again = CreateDbContext();

                return again.MailMessages.AsNoTracking().FirstOrDefault(x => x.Key == message.Key) ?? throw new InvalidOperationException("The mail could not be recorded.");
            }

            return message;
        }

        /// <summary>
        /// Returns a mail of the outbox.
        /// </summary>
        /// <param name="id">The mail.</param>
        /// <returns>The mail, or <see langword="null"/>.</returns>
        public static MailMessage GetMailMessage(Guid id)
        {
            using var db = CreateDbContext();

            return db.MailMessages.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// Returns the mails that are due and held by no worker, the oldest first. They are
        /// candidates only: a worker claims each with <see cref="ClaimMailMessage"/> right before
        /// it sends it.
        /// </summary>
        /// <param name="now">The current time (UTC).</param>
        /// <param name="limit">The most mails to return.</param>
        /// <returns>The mails.</returns>
        public static IReadOnlyList<MailMessage> GetDueMailMessages(DateTime now, int limit)
        {
            using var db = CreateDbContext();

            return [.. db.MailMessages
                .AsNoTracking()
                .Where(x => x.State == MailMessageState.Pending && x.NextAttempt <= now && (x.LockedUntil == null || x.LockedUntil < now))
                .OrderBy(x => x.NextAttempt)
                .ThenBy(x => x.RawId)
                .Take(limit)];
        }

        /// <summary>
        /// Claims a mail for a worker for the length of a lease, if it is still due and no other
        /// worker holds it.
        /// </summary>
        /// <param name="id">The mail.</param>
        /// <param name="worker">The worker claiming.</param>
        /// <param name="now">The current time (UTC).</param>
        /// <param name="lease">How long the claim holds.</param>
        /// <returns>The claimed mail as stored, or <see langword="null"/>.</returns>
        public static MailMessage ClaimMailMessage(Guid id, string worker, DateTime now, TimeSpan lease)
        {
            using var db = CreateDbContext();

            var stored = db.MailMessages.FirstOrDefault(x => x.Id == id);

            if (stored is null || stored.State != MailMessageState.Pending || stored.NextAttempt > now || stored.LockedUntil >= now)
            {
                return null;
            }

            stored.LockedBy = worker;
            stored.LockedUntil = now + lease;
            stored.Version = Guid.NewGuid();

            try
            {
                db.SaveChanges();

                return stored;
            }
            catch (DbUpdateConcurrencyException)
            {
                // another worker claimed it first
                return null;
            }
        }

        /// <summary>
        /// Returns the newest mails of the outbox.
        /// </summary>
        /// <param name="state">Only mails in this state, or <c>null</c> for all.</param>
        /// <param name="limit">The most mails to return.</param>
        /// <returns>The mails, the newest first.</returns>
        public static IReadOnlyList<MailMessage> GetMailMessages(MailMessageState? state, int limit)
        {
            using var db = CreateDbContext();

            return [.. db.MailMessages
                .AsNoTracking()
                .Where(x => state == null || x.State == state)
                .OrderByDescending(x => x.Created)
                .ThenByDescending(x => x.RawId)
                .Take(limit)];
        }

        /// <summary>
        /// Counts the mails of the outbox by state.
        /// </summary>
        /// <returns>The number of mails per state.</returns>
        public static IReadOnlyDictionary<MailMessageState, int> CountMailMessages()
        {
            using var db = CreateDbContext();

            return db.MailMessages
                .AsNoTracking()
                .GroupBy(x => x.State)
                .Select(x => new { x.Key, Count = x.Count() })
                .ToDictionary(x => x.Key, x => x.Count);
        }

        /// <summary>
        /// Writes the new state of a mail and releases it. The write counts only while the mail
        /// is as it was read: a worker whose lease ran out does not overwrite the outcome of the
        /// one that took the mail over.
        /// </summary>
        /// <param name="message">The mail with its new state, as read or claimed before.</param>
        /// <returns><see langword="true"/> when it was written.</returns>
        public static bool UpdateMailMessage(MailMessage message)
        {
            ArgumentNullException.ThrowIfNull(message);

            using var db = CreateDbContext();

            var stored = db.MailMessages.FirstOrDefault(x => x.Id == message.Id);

            if (stored is null || stored.Version != message.Version)
            {
                return false;
            }

            stored.State = message.State;
            stored.Attempts = message.Attempts;
            stored.NextAttempt = message.NextAttempt;
            stored.LastError = message.LastError;
            stored.Sent = message.Sent;
            stored.LockedBy = null;
            stored.LockedUntil = null;
            stored.Version = Guid.NewGuid();

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }

            message.LockedBy = null;
            message.LockedUntil = null;
            message.Version = stored.Version;

            return true;
        }

        /// <summary>
        /// Removes the mails sent or given up before a point in time.
        /// </summary>
        /// <param name="before">The point in time (UTC).</param>
        /// <returns>How many mails were removed.</returns>
        public static int PruneMailMessages(DateTime before)
        {
            using var db = CreateDbContext();

            var stale = db.MailMessages
                .Where(x => x.State != MailMessageState.Pending && x.Created < before)
                .ToList();

            db.MailMessages.RemoveRange(stale);
            db.SaveChanges();

            return stale.Count;
        }
    }
}
