using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="SecondFactorRecoveryCode"/>.
    /// </summary>
    internal class SecondFactorRecoveryCodeConfiguration : IEntityTypeConfiguration<SecondFactorRecoveryCode>
    {
        /// <summary>
        /// Configures the entity type mapping for the SecondFactorRecoveryCode entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<SecondFactorRecoveryCode> builder)
        {
            builder.ToTable("SecondFactorRecoveryCode");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.SecondFactorId)
                .HasColumnName("SecondFactor")
                .IsRequired();

            builder.HasOne(x => x.SecondFactor)
                .WithMany(x => x.RecoveryCodes)
                .HasForeignKey(x => x.SecondFactorId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CodeHash)
                .HasColumnName("CodeHash")
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(x => x.Used)
                .HasColumnName("Used");
        }
    }
}
