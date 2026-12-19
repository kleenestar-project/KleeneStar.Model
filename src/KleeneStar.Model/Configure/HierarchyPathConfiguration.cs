using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="HierarchyPath"/>.
    /// </summary>
    internal class HierarchyPathConfiguration : IEntityTypeConfiguration<HierarchyPath>
    {
        /// <summary>
        /// Configures the entity type mapping for the hierarchy path entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<HierarchyPath> builder)
        {
            builder.ToTable("HierarchyPath");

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

            builder.Property(x => x.ViewKey)
                .HasColumnName("ViewKey")
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(x => x.ContextKey)
                .HasColumnName("ContextKey")
                .HasMaxLength(256);

            builder.Property(x => x.Levels)
                .HasColumnName("Levels")
                .IsRequired();

            builder.Property(x => x.OwnerId)
                .HasColumnName("Owner")
                .IsRequired();

            builder.HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .HasPrincipalKey(i => i.Id)
                .OnDelete(DeleteBehavior.Restrict);

            // the recipients are a list of ids rather than a join table, like the clearance of a
            // security level: read as a whole when the chip lists the paths, written as a whole
            // by the one dialog that edits them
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

            builder.Property(x => x.Ordinal)
                .HasColumnName("Ordinal");

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();

            // the chip is filled on every visit of one view, so the lookup that fills it is the
            // one worth indexing
            builder.HasIndex(x => new { x.ViewKey, x.ContextKey });

            builder.HasIndex(x => x.Id)
                .IsUnique();
        }
    }
}
