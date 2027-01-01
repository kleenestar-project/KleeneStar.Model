using KleeneStar.Model.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// A one-time code that stands in for the authenticator app when its device is lost.
    /// </summary>
    /// <remarks>
    /// The codes are shown once, when they are issued; only their hashes are stored. They do not
    /// depend on the key the secret of the second factor is encrypted with, so they still work
    /// when that key was changed.
    /// </remarks>
    public class SecondFactorRecoveryCode : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the code.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the second factor the code stands in for.
        /// </summary>
        [WqlIgnore]
        public Guid SecondFactorId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for the second factor.
        /// </summary>
        [JsonIgnore]
        public SecondFactor SecondFactor { get; set; }

        /// <summary>
        /// Gets or sets the hash of the code. The code itself is never persisted.
        /// </summary>
        [JsonIgnore]
        [AuditRedacted]
        [WqlIgnore]
        public string CodeHash { get; set; }

        /// <summary>
        /// Gets or sets the date and time the code was used, or <see langword="null"/> while it
        /// still works.
        /// </summary>
        public DateTime? Used { get; set; }

        /// <summary>
        /// Initializes a new instance of the class with a fresh id.
        /// </summary>
        public SecondFactorRecoveryCode()
        {
            Id = Guid.NewGuid();
        }
    }
}
