using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Maps the organizations.
    /// </summary>
    internal class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        /// <summary>
        /// Configures the entity.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            var comparer = new ValueComparer<List<Guid>>
            (
                (a, b) => (a ?? new List<Guid>()).SequenceEqual(b ?? new List<Guid>()),
                v => v == null ? 0 : v.Aggregate(0, (hash, x) => HashCode.Combine(hash, x)),
                v => v == null ? new List<Guid>() : v.ToList()
            );

            // compared and copied as what is stored, since the entries are changed in place
            var responsibilities = new ValueComparer<List<OrganizationResponsibility>>
            (
                (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions)null),
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null).GetHashCode(),
                v => JsonSerializer.Deserialize<List<OrganizationResponsibility>>(JsonSerializer.Serialize(v, (JsonSerializerOptions)null), (JsonSerializerOptions)null)
            );

            builder.ToTable("Organization");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.Name).HasColumnName("Name").IsRequired().HasMaxLength(64);
            builder.Property(x => x.Description).HasColumnName("Description");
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
            builder.Property(x => x.IdentityIds)
                .HasColumnName("Identities")
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v) ? new List<Guid>() : JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions)null),
                    comparer
                );
            builder.Property(x => x.Codes).HasColumnName("Codes").IsRequired();
            builder.Property(x => x.Responsibilities)
                .HasColumnName("Responsibilities")
                .IsRequired()
                .HasConversion
                (
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v) ? new List<OrganizationResponsibility>() : JsonSerializer.Deserialize<List<OrganizationResponsibility>>(v, (JsonSerializerOptions)null),
                    responsibilities
                );
            builder.Property(x => x.ParentId).HasColumnName("Parent");
            builder.Property(x => x.Created).HasColumnName("Created").IsRequired();
            builder.Property(x => x.Updated).HasColumnName("Updated").IsRequired();
            builder.HasIndex(x => x.Id).IsUnique();
        }
    }
}
