using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for the second factor of internal accounts and for what the
    /// installation demands of a sign-in.
    /// </summary>
    /// <remarks>
    /// Whether a code is accepted depends on what was accepted before it, so every method here
    /// decides and writes in one step: it reads the record, judges it and saves it under its
    /// concurrency token (<see cref="SecondFactor.Revision"/>). A write that came in between
    /// makes the save fail, and the method judges the new state instead.
    /// </remarks>
    internal static partial class ModelHub
    {
        /// <summary>
        /// How often a change of a second factor is judged anew after another write came first.
        /// </summary>
        private const int SecondFactorRounds = 10;

        /// <summary>
        /// Returns the second factor of an account.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <returns>The second factor with its recovery codes, or <see langword="null"/>.</returns>
        public static SecondFactor GetSecondFactor(Guid identityId)
        {
            using var db = CreateDbContext();

            return db.SecondFactors
                .AsNoTracking()
                .Include(x => x.RecoveryCodes)
                .FirstOrDefault(x => x.IdentityId == identityId);
        }

        /// <summary>
        /// Returns the accounts that have a confirmed second factor.
        /// </summary>
        /// <returns>The ids of the accounts.</returns>
        public static IReadOnlySet<Guid> GetSecondFactorIdentityIds()
        {
            using var db = CreateDbContext();

            return db.SecondFactors
                .AsNoTracking()
                .Where(x => x.Secret != null)
                .Select(x => x.IdentityId)
                .ToHashSet();
        }

        /// <summary>
        /// Stores the secret of a setup that has to be confirmed. A secret in force stays.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="secret">The encrypted secret.</param>
        /// <returns><see langword="true"/> when the secret was stored.</returns>
        public static bool SetPendingSecondFactor(Guid identityId, string secret)
        {
            return ChangeSecondFactor(identityId, create: true, (_, factor) =>
            {
                factor.PendingSecret = secret;

                return true;
            });
        }

        /// <summary>
        /// Puts the secret of a confirmed setup in force and replaces the recovery codes.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="pendingSecret">The encrypted secret the confirming code was checked against.</param>
        /// <param name="step">The time step of the confirming code, which is spent with it.</param>
        /// <param name="codeHashes">The hashes of the new recovery codes.</param>
        /// <param name="now">The point in time, in UTC.</param>
        /// <returns><see langword="false"/> when the setup is no longer the one confirmed.</returns>
        public static bool ActivateSecondFactor(Guid identityId, string pendingSecret, long step, IEnumerable<string> codeHashes, DateTime now)
        {
            return ChangeSecondFactor(identityId, create: false, (db, factor) =>
            {
                if (string.IsNullOrEmpty(pendingSecret) || !string.Equals(factor.PendingSecret, pendingSecret, StringComparison.Ordinal))
                {
                    return false;
                }

                factor.Secret = pendingSecret;
                factor.PendingSecret = null;
                factor.Activated = now;
                factor.LastStep = step;
                factor.Failures = 0;
                factor.LockedUntil = null;

                ReplaceRecoveryCodes(db, factor, codeHashes);

                return true;
            });
        }

        /// <summary>
        /// Counts an attempt before its code is looked at, so attempts sent at the same time
        /// cannot share one count. The confirmation of a setup counts like a check.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="now">The point in time, in UTC.</param>
        /// <param name="lockFor">Answers how long the given number of attempts without an
        /// accepted code locks the check, or <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when the code may be looked at;
        /// <see langword="false"/> while the check is locked or there is nothing to check.</returns>
        public static bool ReserveSecondFactorAttempt(Guid identityId, DateTime now, Func<int, TimeSpan?> lockFor)
        {
            return ChangeSecondFactor(identityId, create: false, (_, factor) =>
            {
                if ((!factor.IsActive() && string.IsNullOrEmpty(factor.PendingSecret)) || factor.LockedUntil > now)
                {
                    return false;
                }

                factor.Failures++;
                factor.LockedUntil = lockFor(factor.Failures) is { } span ? now + span : null;

                return true;
            });
        }

        /// <summary>
        /// Spends the time step of an accepted code and forgets the attempts before it.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="secret">The encrypted secret the code was checked against.</param>
        /// <param name="step">The time step of the code.</param>
        /// <returns><see langword="false"/> when the step was spent already or the secret is no
        /// longer in force.</returns>
        public static bool SpendSecondFactorStep(Guid identityId, string secret, long step)
        {
            return ChangeSecondFactor(identityId, create: false, (_, factor) =>
            {
                if (!factor.IsActive() || !string.Equals(factor.Secret, secret, StringComparison.Ordinal) || step <= factor.LastStep)
                {
                    return false;
                }

                factor.LastStep = step;
                factor.Failures = 0;
                factor.LockedUntil = null;

                return true;
            });
        }

        /// <summary>
        /// Spends a recovery code and forgets the attempts before it.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="codeHash">The hash of the code.</param>
        /// <param name="now">The point in time, in UTC.</param>
        /// <returns><see langword="false"/> when the account has no such unused code.</returns>
        public static bool SpendRecoveryCode(Guid identityId, string codeHash, DateTime now)
        {
            return ChangeSecondFactor(identityId, create: false, (_, factor) =>
            {
                var code = factor.IsActive()
                    ? factor.RecoveryCodes.FirstOrDefault(x => x.Used is null && string.Equals(x.CodeHash, codeHash, StringComparison.Ordinal))
                    : null;

                if (code is null)
                {
                    return false;
                }

                code.Used = now;
                factor.Failures = 0;
                factor.LockedUntil = null;

                return true;
            });
        }

        /// <summary>
        /// Replaces the recovery codes of a second factor in force; the earlier ones stop working.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="codeHashes">The hashes of the new codes.</param>
        /// <returns><see langword="false"/> when the account has no second factor.</returns>
        public static bool ReplaceRecoveryCodes(Guid identityId, IEnumerable<string> codeHashes)
        {
            return ChangeSecondFactor(identityId, create: false, (db, factor) =>
            {
                if (!factor.IsActive())
                {
                    return false;
                }

                ReplaceRecoveryCodes(db, factor, codeHashes);

                return true;
            });
        }

        /// <summary>
        /// Removes the second factor of an account, a setup that was not confirmed included.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <returns><see langword="true"/> when a second factor was in force.</returns>
        public static bool RemoveSecondFactor(Guid identityId)
        {
            var active = false;

            return ChangeSecondFactor(identityId, create: false, (db, factor) =>
            {
                active = factor.IsActive();
                RemoveSecondFactor(db, factor);

                return true;
            }) && active;
        }

        /// <summary>
        /// Returns what the installation demands of a sign-in.
        /// </summary>
        /// <returns>The stored policy, or one that demands nothing.</returns>
        public static SignInPolicy GetSignInPolicy()
        {
            using var db = CreateDbContext();

            return db.SignInPolicies
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == SignInPolicy.SingletonId) ?? new SignInPolicy();
        }

        /// <summary>
        /// Stores whether every internal account needs a second factor.
        /// </summary>
        /// <param name="required">Whether it does.</param>
        /// <returns>The stored policy.</returns>
        public static SignInPolicy SetSecondFactorRequired(bool required)
        {
            using var db = CreateDbContext();

            var policy = db.SignInPolicies.FirstOrDefault(x => x.Id == SignInPolicy.SingletonId);

            if (policy is null)
            {
                policy = new SignInPolicy();
                db.SignInPolicies.Add(policy);
            }

            policy.SecondFactorRequired = required;
            db.SaveChanges();

            return policy;
        }

        /// <summary>
        /// Judges and writes a second factor in one step.
        /// </summary>
        /// <param name="identityId">The account.</param>
        /// <param name="create">Whether a record is created for an account that has none.</param>
        /// <param name="change">Changes the record, or answers <see langword="false"/> to leave
        /// it as it is.</param>
        /// <returns><see langword="true"/> when the change was stored.</returns>
        private static bool ChangeSecondFactor(Guid identityId, bool create, Func<KleeneStarDbContext, SecondFactor, bool> change)
        {
            for (var round = 1; ; round++)
            {
                using var db = CreateDbContext();

                var factor = db.SecondFactors
                    .Include(x => x.RecoveryCodes)
                    .FirstOrDefault(x => x.IdentityId == identityId);

                if (factor is null)
                {
                    if (!create)
                    {
                        return false;
                    }

                    factor = new SecondFactor { IdentityId = identityId };
                    db.SecondFactors.Add(factor);
                }

                if (!change(db, factor))
                {
                    return false;
                }

                factor.Revision++;

                try
                {
                    db.SaveChanges();

                    return true;
                }
                catch (DbUpdateException) when (round < SecondFactorRounds)
                {
                    // another write came first (the concurrency token, or the one record per
                    // account); its result is what has to be judged
                }
            }
        }

        /// <summary>
        /// Exchanges the recovery codes of a tracked second factor.
        /// </summary>
        /// <param name="db">The context tracking it.</param>
        /// <param name="factor">The second factor.</param>
        /// <param name="codeHashes">The hashes of the new codes.</param>
        private static void ReplaceRecoveryCodes(KleeneStarDbContext db, SecondFactor factor, IEnumerable<string> codeHashes)
        {
            db.SecondFactorRecoveryCodes.RemoveRange([.. factor.RecoveryCodes]);
            db.SecondFactorRecoveryCodes.AddRange((codeHashes ?? []).Select(x => new SecondFactorRecoveryCode
            {
                SecondFactorId = factor.Id,
                CodeHash = x
            }));
        }

        /// <summary>
        /// Removes a tracked second factor with its recovery codes.
        /// </summary>
        /// <param name="db">The context tracking it.</param>
        /// <param name="factor">The second factor.</param>
        private static void RemoveSecondFactor(KleeneStarDbContext db, SecondFactor factor)
        {
            db.SecondFactorRecoveryCodes.RemoveRange([.. factor.RecoveryCodes]);
            db.SecondFactors.Remove(factor);
        }
    }
}
