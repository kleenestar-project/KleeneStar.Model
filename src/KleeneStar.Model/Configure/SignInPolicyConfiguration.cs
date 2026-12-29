using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="SignInPolicy"/>.
    /// </summary>
    internal class SignInPolicyConfiguration : IEntityTypeConfiguration<SignInPolicy>
    {
        /// <summary>
        /// Configures the entity type mapping for the SignInPolicy entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<SignInPolicy> builder)
        {
            builder.ToTable("SignInPolicy");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.SecondFactorRequired)
                .HasColumnName("SecondFactorRequired")
                .IsRequired();

            // the policy is a singleton
            builder.HasIndex(x => x.Id)
                .IsUnique();
        }
    }
}
