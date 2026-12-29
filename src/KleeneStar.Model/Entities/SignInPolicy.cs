using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// What the installation demands of a sign-in. Holds a single record; an installation
    /// without one demands nothing beyond the password.
    /// </summary>
    public class SignInPolicy : IEntity
    {
        /// <summary>
        /// The id of the one record.
        /// </summary>
        public static readonly Guid SingletonId = Guid.Parse("7C0E5B92-3D41-4A8F-B6C7-19E2D84F5A30");

        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets whether every internal account needs a second factor to sign in.
        /// </summary>
        public bool SecondFactorRequired { get; set; }

        /// <summary>
        /// Initializes a new instance of the class as the one record.
        /// </summary>
        public SignInPolicy()
        {
            Id = SingletonId;
        }
    }
}
