using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="ObjectPlanning"/>.
    /// </summary>
    internal class ObjectPlanningConfiguration : IEntityTypeConfiguration<ObjectPlanning>
    {
        /// <summary>
        /// Configures the entity type mapping for the ObjectPlanning entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<ObjectPlanning> builder)
        {
            builder.ToTable("ObjectPlanning");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.ObjectId)
                .HasColumnName("Object")
                .IsRequired();

            builder.HasOne(x => x.Object)
                .WithMany()
                .HasForeignKey(x => x.ObjectId)
                .HasPrincipalKey(o => o.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.SprintId)
                .HasColumnName("Sprint");

            builder.HasOne(x => x.Sprint)
                .WithMany()
                .HasForeignKey(x => x.SprintId)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(x => x.Rank)
                .HasColumnName("Rank")
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(x => x.ObjectId)
                .IsUnique();
        }
    }
}
