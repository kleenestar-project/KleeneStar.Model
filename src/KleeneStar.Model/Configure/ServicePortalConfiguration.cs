using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// The table of the service portals.
    /// </summary>
    internal class ServicePortalConfiguration : IEntityTypeConfiguration<ServicePortal>
    {
        /// <summary>
        /// Configures the table.
        /// </summary>
        /// <param name="builder">The builder of the entity.</param>
        public void Configure(EntityTypeBuilder<ServicePortal> builder)
        {
            var comparer = new ValueComparer<List<Guid>>
            (
                (a, b) => (a ?? new List<Guid>()).SequenceEqual(b ?? new List<Guid>()),
                v => v == null ? 0 : v.Aggregate(0, (hash, x) => HashCode.Combine(hash, x)),
                v => v == null ? new List<Guid>() : v.ToList()
            );

            builder.ToTable("ServicePortal");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.Key).HasColumnName("Key").IsRequired().HasMaxLength(64);
            builder.Property(x => x.Name).HasColumnName("Name").IsRequired().HasMaxLength(64);
            builder.Property(x => x.Description).HasColumnName("Description");
            builder.Property(x => x.Icon)
                .HasColumnName("Icon")
                .HasMaxLength(256)
                .HasConversion
                (
                    icon => icon != null && icon.Uri != null ? icon.Uri.ToString() : null,
                    uri => string.IsNullOrEmpty(uri) ? null : ImageIcon.FromString(uri)
                );

            builder.Property(x => x.Background)
                .HasColumnName("Background")
                .HasMaxLength(256)
                .HasConversion
                (
                    icon => icon != null && icon.Uri != null ? icon.Uri.ToString() : null,
                    uri => string.IsNullOrEmpty(uri) ? null : ImageIcon.FromString(uri)
                );
            builder.Property(x => x.Active).HasColumnName("Active");
            builder.Property(x => x.TenantIds)
                .HasColumnName("Tenants")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v) ? new List<Guid>() : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null),
                    comparer
                );
            builder.Property(x => x.GroupIds)
                .HasColumnName("Groups")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v) ? new List<Guid>() : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null),
                    comparer
                );
            builder.Property(x => x.KnowledgeClassIds)
                .HasColumnName("KnowledgeClasses")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v) ? new List<Guid>() : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null),
                    comparer
                );
            builder.Property(x => x.Created).HasColumnName("Created").IsRequired();
            builder.Property(x => x.Updated).HasColumnName("Updated").IsRequired();
            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => x.Key).IsUnique();
        }
    }
}
