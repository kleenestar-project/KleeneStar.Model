using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Provides the Entity Framework Core configuration for the settings of the plugins.
    /// </summary>
    internal class PluginSettingConfiguration : IEntityTypeConfiguration<PluginSetting>
    {
        /// <summary>
        /// Configures the entity type mapping for the PluginSetting entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<PluginSetting> builder)
        {
            builder.ToTable("PluginSetting");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.HasIndex(x => x.Id)
                .IsUnique();

            builder.Property(x => x.PluginId)
                .HasColumnName("Plugin")
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(x => x.WorkspaceId)
                .HasColumnName("Workspace");

            // the settings of a workspace go with it; those of the installation name none
            builder.HasOne<Workspace>()
                .WithMany()
                .HasForeignKey(x => x.WorkspaceId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(128);

            // one record per name; a database that treats two empty workspaces as different is
            // guarded by the index of the ids, which are derived from the name
            builder.HasIndex(x => new { x.PluginId, x.WorkspaceId, x.Name })
                .IsUnique();

            builder.Property(x => x.Value)
                .HasColumnName("Value");

            builder.Property(x => x.UpdatedById)
                .HasColumnName("UpdatedBy");

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();
        }
    }
}
