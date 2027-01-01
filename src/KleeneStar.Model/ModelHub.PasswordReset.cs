using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for the credentials of identities: their password and the
    /// one-time links that set it.
    /// </summary>
    /// <remarks>
    /// The password is written here and nowhere else. <see cref="Update(Identity)"/> writes a
    /// whole row, and every copy of an identity that has been out to a client comes back with
    /// its hash blanked - so a profile save that went through it would wipe the password.
    /// These methods touch the credential columns alone, on a freshly read row.
    /// </remarks>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Stores a new password hash on an identity.
        /// </summary>
        /// <param name="identityId">The identity.</param>
        /// <param name="hash">The hash, or <see langword="null"/> to remove the password.</param>
        /// <param name="changed">The point in time the password was set.</param>
        /// <param name="changeRequired">
        /// Whether the owner has to change the password before doing anything else
        /// (<see cref="Identity.PasswordChangeRequired"/>), or <see langword="null"/> to keep the
        /// stored mark (a fresh hash of the same password).
        /// </param>
        /// <returns><see langword="true"/> when the identity exists.</returns>
        public static bool SetPasswordHash(Guid identityId, string hash, DateTime? changed, bool? changeRequired = null)
        {
            using var db = CreateDbContext();

            var identity = db.Identities.FirstOrDefault(x => x.Id == identityId);

            if (identity is null)
            {
                return false;
            }

            identity.PasswordHash = hash;
            identity.PasswordChanged = changed;

            if (changeRequired.HasValue)
            {
                identity.PasswordChangeRequired = changeRequired.Value;
            }

            db.SaveChanges();

            return true;
        }

        /// <summary>
        /// Replaces the password hash of an identity, provided it is still the hash the caller
        /// checked a password against.
        /// </summary>
        /// <remarks>
        /// Checking a password and storing a new one are two steps, and a write that does not
        /// look back loses whatever happened between them: two changes confirmed with the same
        /// password would both succeed and only the later one hold, and a fresh hash of an old
        /// password written by a sign-in would undo a change made meanwhile. Comparing the
        /// stored hash in the same statement as the write closes that gap.
        ///
        /// On a relational store it is one <c>UPDATE … WHERE</c>, atomic in the database and so
        /// across processes. The bulk statement passes the <c>SaveChanges</c> interceptors, so the
        /// version of <see cref="Identity"/> is advanced here. The in-memory store of the tests
        /// has no bulk update; it compares and writes under a lock of this process instead.
        /// </remarks>
        /// <param name="identityId">The identity.</param>
        /// <param name="expectedHash">The hash the password was checked against.</param>
        /// <param name="hash">The new hash.</param>
        /// <param name="changed">The point in time the password was set.</param>
        /// <param name="changeRequired">
        /// Whether the owner has to change the password before doing anything else, or
        /// <see langword="null"/> to keep the stored mark.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when the hash was replaced; <see langword="false"/> when the
        /// identity is gone or its hash is no longer the expected one.
        /// </returns>
        public static bool ReplacePasswordHash(Guid identityId, string expectedHash, string hash, DateTime? changed, bool? changeRequired = null)
        {
            using var db = CreateDbContext();

            if (db.Database.IsRelational())
            {
                var rows = db.Identities
                    .Where(x => x.Id == identityId && x.PasswordHash == expectedHash)
                    .ExecuteUpdate(s =>
                    {
                        s.SetProperty(x => x.PasswordHash, hash);
                        s.SetProperty(x => x.PasswordChanged, changed);

                        if (changeRequired is { } required)
                        {
                            s.SetProperty(x => x.PasswordChangeRequired, required);
                        }
                    });

                if (rows > 0)
                {
                    EntityVersions.Advance([typeof(Identity)]);
                }

                return rows == 1;
            }

            lock (InMemoryCredentialLock)
            {
                var identity = db.Identities.FirstOrDefault(x => x.Id == identityId);

                if (identity is null || !string.Equals(identity.PasswordHash, expectedHash, StringComparison.Ordinal))
                {
                    return false;
                }

                identity.PasswordHash = hash;
                identity.PasswordChanged = changed;

                if (changeRequired.HasValue)
                {
                    identity.PasswordChangeRequired = changeRequired.Value;
                }

                db.SaveChanges();

                return true;
            }
        }

        /// <summary>
        /// Reads the password hash an identity carries now, past any copy of the identity a
        /// request has already read.
        /// </summary>
        /// <param name="identityId">The identity.</param>
        /// <returns>The stored hash, or <see langword="null"/> when there is none or no identity.</returns>
        public static string GetPasswordHash(Guid identityId)
        {
            using var db = CreateDbContext();

            return db.Identities
                .AsNoTracking()
                .Where(x => x.Id == identityId)
                .Select(x => x.PasswordHash)
                .FirstOrDefault();
        }

        /// <summary>
        /// Serializes <see cref="ReplacePasswordHash"/> on a store without bulk updates, where
        /// the comparison and the write are two statements.
        /// </summary>
        private static readonly System.Threading.Lock InMemoryCredentialLock = new();

        /// <summary>
        /// Binds an external account to the subject its source knows it by.
        /// </summary>
        /// <param name="identityId">The identity.</param>
        /// <param name="subject">The subject.</param>
        /// <returns><see langword="true"/> when the identity exists.</returns>
        public static bool SetExternalSubject(Guid identityId, string subject)
        {
            using var db = CreateDbContext();

            var identity = db.Identities.FirstOrDefault(x => x.Id == identityId);

            if (identity is null)
            {
                return false;
            }

            identity.ExternalSubject = subject;

            db.SaveChanges();

            return true;
        }

        /// <summary>
        /// Returns the reset link whose secret hashes to the supplied value.
        /// </summary>
        /// <param name="tokenHash">The hash of the link's secret.</param>
        /// <returns>The link, or <see langword="null"/>.</returns>
        public static PasswordReset GetPasswordResetByHash(string tokenHash)
        {
            if (string.IsNullOrEmpty(tokenHash))
            {
                return null;
            }

            using var db = CreateDbContext();

            return db.PasswordResets
                .AsNoTracking()
                .FirstOrDefault(x => x.TokenHash == tokenHash);
        }

        /// <summary>
        /// Stores a new reset link and spends every link of the same account that is still
        /// open, in one save - so an account never has two links that work.
        /// </summary>
        /// <param name="reset">The link to store.</param>
        public static void AddPasswordReset(PasswordReset reset)
        {
            ArgumentNullException.ThrowIfNull(reset);

            using var db = CreateDbContext();

            var now = DateTime.UtcNow;

            foreach (var open in db.PasswordResets.Where(x => x.IdentityId == reset.IdentityId && x.Used == null))
            {
                open.Used = now;
            }

            db.PasswordResets.Add(reset);
            db.SaveChanges();
        }

        /// <summary>
        /// Spends a reset link and sets the password it was issued for, in one save.
        /// </summary>
        /// <remarks>
        /// The link is re-read inside the write and must still be open, so two submissions of
        /// the same link cannot both set a password. A link of the administrator's recovery
        /// (<see cref="PasswordReset.RemovesSecondFactor"/>) removes the second factor with it.
        /// </remarks>
        /// <param name="resetId">The link.</param>
        /// <param name="hash">The hash of the new password.</param>
        /// <param name="keepChangeRequired">
        /// Whether a required change (<see cref="Entities.Identity.PasswordChangeRequired"/>) stays
        /// marked, because the password set is the one the account already had.
        /// </param>
        /// <returns>The identity whose password was set, or <see langword="null"/> when the
        /// link was no longer open.</returns>
        public static Guid? CompletePasswordReset(Guid resetId, string hash, bool keepChangeRequired = false)
        {
            using var db = CreateDbContext();

            var now = DateTime.UtcNow;
            var reset = db.PasswordResets.FirstOrDefault(x => x.Id == resetId);

            if (reset is null || !reset.IsOpen(now))
            {
                return null;
            }

            var identity = db.Identities.FirstOrDefault(x => x.Id == reset.IdentityId);

            if (identity is null)
            {
                return null;
            }

            reset.Used = now;
            identity.PasswordHash = hash;
            identity.PasswordChanged = now;

            // the owner chose this password, so nobody else knows it - unless it is the one that
            // had to be changed, which somebody else may still know
            if (!keepChangeRequired)
            {
                identity.PasswordChangeRequired = false;
            }

            if (reset.RemovesSecondFactor
                && db.SecondFactors.Include(x => x.RecoveryCodes).FirstOrDefault(x => x.IdentityId == identity.Id) is { } factor)
            {
                RemoveSecondFactor(db, factor);
            }

            db.SaveChanges();

            return identity.Id;
        }
    }
}
