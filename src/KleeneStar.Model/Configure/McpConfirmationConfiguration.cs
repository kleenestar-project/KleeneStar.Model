using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Provides configuration for the <see cref="McpConfirmation"/> entity type.
    /// </summary>
    internal class McpConfirmationConfiguration : IEntityTypeConfiguration<McpConfirmation>
    {
        /// <summary>
        /// Configures the entity type.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<McpConfirmation> builder)
        {
            builder.ToTable("McpConfirmation");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.Used)
                .HasColumnName("Used")
                .IsRequired();

            builder.Property(x => x.Expires)
                .HasColumnName("Expires")
                .IsRequired();

            // the index is what makes a confirmation good for one use
            builder.HasIndex(x => x.Id)
                .IsUnique();

            builder.HasIndex(x => x.Expires);
        }
    }
}
