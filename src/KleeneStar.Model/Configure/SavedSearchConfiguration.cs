using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="SavedSearch"/>.
    /// </summary>
    internal class SavedSearchConfiguration : IEntityTypeConfiguration<SavedSearch>
    {
        /// <summary>
        /// Configures the entity type mapping for the SavedSearch entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<SavedSearch> builder)
        {
            builder.ToTable("SavedSearch");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.Description)
                .HasColumnName("Description");

            builder.Property(x => x.Query)
                .HasColumnName("Query");

            builder.Property(x => x.Columns)
                .HasColumnName("Columns");

            builder.Property(x => x.OwnerId)
                .HasColumnName("Owner")
                .IsRequired();

            builder.HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .HasPrincipalKey(i => i.Id)
                .OnDelete(DeleteBehavior.Restrict);

            // the recipients are a list of ids rather than a join table, as on a hierarchy path:
            // read as a whole when the sidebar lists what is shared, written as a whole by the
            // dialog that edits them
            builder.Property(x => x.SharedWith)
                .HasColumnName("SharedWith")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v)
                        ? new List<Guid>()
                        : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null)
                );

            builder.Property(x => x.SharedEditWith)
                .HasColumnName("SharedEditWith")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v)
                        ? new List<Guid>()
                        : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null)
                );

            builder.Property(x => x.Favorite)
                .HasColumnName("Favorite")
                .IsRequired();

            builder.Property(x => x.LastUsed)
                .HasColumnName("LastUsed")
                .IsRequired();

            builder.Property(x => x.State)
                .HasColumnName("State")
                .IsRequired();

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();

            builder.HasIndex(x => x.OwnerId);
        }
    }
}
