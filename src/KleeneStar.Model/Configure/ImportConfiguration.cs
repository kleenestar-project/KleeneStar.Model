using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="ImportDefinition"/>.
    /// </summary>
    internal class ImportDefinitionConfiguration : IEntityTypeConfiguration<ImportDefinition>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ImportDefinition> builder)
        {
            builder.ToTable("ImportDefinition");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(128);
            builder.Property(x => x.SourceType).IsRequired().HasMaxLength(64);
            builder.Property(x => x.KeyColumn).HasMaxLength(256);
            builder.Property(x => x.TimeOfDay).HasMaxLength(8);
            builder.Property(x => x.CreatorId).HasColumnName("Creator");

            builder.HasOne(x => x.Workspace)
                .WithMany()
                .HasForeignKey(x => x.WorkspaceId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Class)
                .WithMany()
                .HasForeignKey(x => x.ClassId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Creator)
                .WithMany()
                .HasForeignKey(x => x.CreatorId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => x.WorkspaceId);
        }
    }

    /// <summary>
    /// Entity Framework Core configuration for <see cref="ImportRun"/>.
    /// </summary>
    internal class ImportRunConfiguration : IEntityTypeConfiguration<ImportRun>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ImportRun> builder)
        {
            builder.ToTable("ImportRun");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);

            builder.HasOne(x => x.Definition)
                .WithMany()
                .HasForeignKey(x => x.DefinitionId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => new { x.DefinitionId, x.Started });
        }
    }

    /// <summary>
    /// Entity Framework Core configuration for <see cref="ImportLink"/>.
    /// </summary>
    internal class ImportLinkConfiguration : IEntityTypeConfiguration<ImportLink>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ImportLink> builder)
        {
            builder.ToTable("ImportLink");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.ExternalKey).IsRequired().HasMaxLength(512);

            builder.HasOne(x => x.Definition)
                .WithMany()
                .HasForeignKey(x => x.DefinitionId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Object)
                .WithMany()
                .HasForeignKey(x => x.ObjectId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => new { x.DefinitionId, x.ExternalKey }).IsUnique();
        }
    }
}
