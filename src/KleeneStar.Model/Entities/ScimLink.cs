using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// What an identity provider knows an account or a group by that it provisions through SCIM,
    /// together with the attributes KleeneStar has no place of its own for.
    /// </summary>
    /// <remarks>
    /// Exactly one of <see cref="IdentityId"/> and <see cref="GroupId"/> is set. A group belongs to
    /// a connection by its link alone; an account belongs to it by its
    /// <see cref="Identity.AuthenticationSource"/>, and the link only adds to that.
    /// </remarks>
    public class ScimLink : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the link.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the connection: the key of the authentication source.
        /// </summary>
        public string Connection { get; set; }

        /// <summary>
        /// Gets or sets the account, or <see langword="null"/> for the link of a group.
        /// </summary>
        [WqlIgnore]
        public Guid? IdentityId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property of <see cref="IdentityId"/>.
        /// </summary>
        [JsonIgnore]
        public Identity Identity { get; set; }

        /// <summary>
        /// Gets or sets the group, or <see langword="null"/> for the link of an account.
        /// </summary>
        [WqlIgnore]
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property of <see cref="GroupId"/>.
        /// </summary>
        [JsonIgnore]
        public Group Group { get; set; }

        /// <summary>
        /// Gets or sets the identifier the provider gave the resource (<c>externalId</c>), or
        /// <see langword="null"/> when it gave none.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets the given name, kept because an account has a display name only and a
        /// provider that does not read back what it wrote writes it again with every run.
        /// </summary>
        public string GivenName { get; set; }

        /// <summary>
        /// Gets or sets the family name (see <see cref="GivenName"/>).
        /// </summary>
        public string FamilyName { get; set; }

        /// <summary>
        /// Gets or sets when the provider created the resource or took it over.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the provider last changed the resource.
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Gets or sets when the provider deleted the account, or <see langword="null"/>. The
        /// account itself stays, disabled, because the records it wrote name it; for the provider
        /// it no longer exists.
        /// </summary>
        public DateTime? Deleted { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public ScimLink()
        {
            Id = Guid.NewGuid();
        }
    }
}
