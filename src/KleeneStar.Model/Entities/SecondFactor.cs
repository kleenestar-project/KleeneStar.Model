using KleeneStar.Model.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The second factor of an internal account: the secret its authenticator app shares with
    /// this installation, and what guards the check of the codes made from it.
    /// </summary>
    /// <remarks>
    /// The record is kept apart from <see cref="Identity"/> on purpose: an identity travels to
    /// clients and through every profile save, and this record must do neither. The secret has to
    /// be readable to check a code, so it is stored encrypted rather than hashed; the core owns
    /// the key. Every write goes through <c>ModelHub.SecondFactor</c>, which advances
    /// <see cref="Revision"/>, so two uses of one code cannot both succeed.
    /// </remarks>
    public class SecondFactor : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the record. It salts the hashes of
        /// <see cref="RecoveryCodes"/>.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the account the second factor belongs to. An account has at most one.
        /// </summary>
        [WqlIgnore]
        public Guid IdentityId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for the account.
        /// </summary>
        [JsonIgnore]
        public Identity Identity { get; set; }

        /// <summary>
        /// Gets or sets the encrypted secret codes are checked against, or
        /// <see langword="null"/> while the first setup is not confirmed.
        /// </summary>
        [JsonIgnore]
        [AuditRedacted]
        [WqlIgnore]
        public string Secret { get; set; }

        /// <summary>
        /// Gets or sets the encrypted secret of a setup that is not confirmed yet, or
        /// <see langword="null"/>. A secret in force keeps working beside it until a code of the
        /// new one confirms the setup.
        /// </summary>
        [JsonIgnore]
        [AuditRedacted]
        [WqlIgnore]
        public string PendingSecret { get; set; }

        /// <summary>
        /// Gets or sets the date and time the secret in force was confirmed.
        /// </summary>
        public DateTime? Activated { get; set; }

        /// <summary>
        /// Gets or sets the time step of the last accepted code. Only a later step is accepted,
        /// so a code that was seen while it was entered is worth nothing afterwards.
        /// </summary>
        [WqlIgnore]
        public long LastStep { get; set; }

        /// <summary>
        /// Gets or sets the number of codes offered since the last accepted one.
        /// </summary>
        [WqlIgnore]
        public int Failures { get; set; }

        /// <summary>
        /// Gets or sets the date and time until which no code is accepted, or
        /// <see langword="null"/>.
        /// </summary>
        [WqlIgnore]
        public DateTime? LockedUntil { get; set; }

        /// <summary>
        /// Gets or sets the number of the last write, the concurrency token of the record.
        /// </summary>
        [WqlIgnore]
        public int Revision { get; set; }

        /// <summary>
        /// Gets or sets the one-time codes that stand in for a lost device.
        /// </summary>
        [JsonIgnore]
        public ICollection<SecondFactorRecoveryCode> RecoveryCodes { get; set; } = [];

        /// <summary>
        /// Determines whether the account is asked for a code.
        /// </summary>
        /// <returns><see langword="true"/> when a setup was confirmed.</returns>
        public bool IsActive()
        {
            return !string.IsNullOrEmpty(Secret);
        }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public SecondFactor()
        {
            Id = Guid.NewGuid();
        }
    }
}
