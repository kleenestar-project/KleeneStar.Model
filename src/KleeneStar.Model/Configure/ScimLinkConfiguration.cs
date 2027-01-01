using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Provides configuration for the <see cref="ScimLink"/> entity type.
    /// </summary>
    internal class ScimLinkConfiguration : IEntityTypeConfiguration<ScimLink>
    {
        /// <summary>
        /// Configures the entity type.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<ScimLink> builder)
        {
            builder.ToTable("ScimLink");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.Connection)
                .HasColumnName("Connection")
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(x => x.IdentityId)
                .HasColumnName("Identity")
                .HasMaxLength(36);

            builder.Property(x => x.GroupId)
                .HasColumnName("Group")
                .HasMaxLength(36);

            builder.Property(x => x.ExternalId)
                .HasColumnName("ExternalId")
                .HasMaxLength(256);

            builder.Property(x => x.GivenName)
                .HasColumnName("GivenName")
                .HasMaxLength(128);

            builder.Property(x => x.FamilyName)
                .HasColumnName("FamilyName")
                .HasMaxLength(128);

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();

            builder.Property(x => x.Deleted)
                .HasColumnName("Deleted");

            // a link says nothing without what it links
            builder.HasOne(x => x.Identity)
                .WithMany()
                .HasForeignKey(x => x.IdentityId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Group)
                .WithMany()
                .HasForeignKey(x => x.GroupId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // one link per account and per group
            builder.HasIndex(x => x.IdentityId)
                .IsUnique();

            builder.HasIndex(x => x.GroupId)
                .IsUnique();

            builder.HasIndex(x => new { x.Connection, x.ExternalId });
        }
    }
}
