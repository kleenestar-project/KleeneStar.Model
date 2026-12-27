using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Maps <see cref="ObjectServiceRequest"/>.
    /// </summary>
    internal class ObjectServiceRequestConfiguration : IEntityTypeConfiguration<ObjectServiceRequest>
    {
        /// <summary>
        /// Configures the entity.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<ObjectServiceRequest> builder)
        {
            builder.ToTable("ObjectServiceRequest");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.ObjectId).HasColumnName("Object").IsRequired();
            builder.Property(x => x.TemplateId).HasColumnName("Template").IsRequired();
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(256);
            builder.HasIndex(x => x.ObjectId).IsUnique();
            builder.HasOne<KleeneStar.Model.Entities.Object>().WithMany().HasForeignKey(x => x.ObjectId).HasPrincipalKey(o => o.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
