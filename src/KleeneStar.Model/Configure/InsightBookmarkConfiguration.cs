using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="InsightBookmark"/>.
    /// </summary>
    internal class InsightBookmarkConfiguration : IEntityTypeConfiguration<InsightBookmark>
    {
        /// <summary>
        /// Configures the entity type mapping for the InsightBookmark entity. A bookmark is
        /// personal and leaves with its owner or its insight.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<InsightBookmark> builder)
        {
            builder.ToTable("InsightBookmark");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.OwnerId)
                .HasColumnName("Owner")
                .IsRequired();

            builder.HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .HasPrincipalKey(i => i.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.InsightId)
                .HasColumnName("Insight")
                .IsRequired();

            builder.HasOne(x => x.Insight)
                .WithMany()
                .HasForeignKey(x => x.InsightId)
                .HasPrincipalKey(w => w.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Favorite)
                .HasColumnName("Favorite")
                .IsRequired();

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();

            builder.HasIndex(x => new { x.OwnerId, x.InsightId }).IsUnique();
        }
    }
}
