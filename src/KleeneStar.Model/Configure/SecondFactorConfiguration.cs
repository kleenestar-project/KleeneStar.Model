using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="SecondFactor"/>.
    /// </summary>
    internal class SecondFactorConfiguration : IEntityTypeConfiguration<SecondFactor>
    {
        /// <summary>
        /// Configures the entity type mapping for the SecondFactor entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<SecondFactor> builder)
        {
            builder.ToTable("SecondFactor");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.IdentityId)
                .HasColumnName("Identity")
                .IsRequired();

            // the second factor dies with the account
            builder.HasOne(x => x.Identity)
                .WithMany()
                .HasForeignKey(x => x.IdentityId)
                .HasPrincipalKey(i => i.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Secret)
                .HasColumnName("Secret")
                .HasMaxLength(256);

            builder.Property(x => x.PendingSecret)
                .HasColumnName("PendingSecret")
                .HasMaxLength(256);

            builder.Property(x => x.Activated)
                .HasColumnName("Activated");

            builder.Property(x => x.LastStep)
                .HasColumnName("LastStep")
                .IsRequired();

            builder.Property(x => x.Failures)
                .HasColumnName("Failures")
                .IsRequired();

            builder.Property(x => x.LockedUntil)
                .HasColumnName("LockedUntil");

            builder.Property(x => x.Revision)
                .HasColumnName("Revision")
                .IsRequired()
                .IsConcurrencyToken();

            builder.HasIndex(x => x.Id)
                .IsUnique();

            // an account has one second factor
            builder.HasIndex(x => x.IdentityId)
                .IsUnique();
        }
    }
}
