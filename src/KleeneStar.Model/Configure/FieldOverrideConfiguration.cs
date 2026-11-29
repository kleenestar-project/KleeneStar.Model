using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Maps class-specific field presentation values.
    /// </summary>
    internal class FieldOverrideConfiguration : IEntityTypeConfiguration<FieldOverride>
    {
        /// <summary>
        /// Configures identity, ownership and field references.
        /// </summary>
        /// <param name="builder">The entity builder.</param>
        public void Configure(EntityTypeBuilder<FieldOverride> builder)
        {
            builder.ToTable("FieldOverride");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.ClassId, x.FieldId }).IsUnique();
            builder.Property(x => x.Label).HasMaxLength(64);
            builder.HasOne<Class>().WithMany().HasForeignKey(x => x.ClassId)
                .HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Field>().WithMany().HasForeignKey(x => x.FieldId)
                .HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
