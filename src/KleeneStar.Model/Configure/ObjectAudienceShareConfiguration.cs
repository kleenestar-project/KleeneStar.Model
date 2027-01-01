using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Maps the shares with groups and organizations.
    /// </summary>
    internal class ObjectAudienceShareConfiguration : IEntityTypeConfiguration<ObjectAudienceShare>
    {
        /// <summary>
        /// Configures the entity.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<ObjectAudienceShare> builder)
        {
            builder.ToTable("ObjectAudienceShare");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.Created).HasColumnName("Created").IsRequired();
            builder.Property(x => x.ObjectId).HasColumnName("Object").IsRequired();
            builder.HasOne(x => x.Object)
                .WithMany()
                .HasForeignKey(x => x.ObjectId)
                .HasPrincipalKey(o => o.Id)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(x => x.GroupId).HasColumnName("Group");
            builder.Property(x => x.OrganizationId).HasColumnName("Organization");
            builder.HasIndex(x => x.ObjectId);
        }
    }
}
