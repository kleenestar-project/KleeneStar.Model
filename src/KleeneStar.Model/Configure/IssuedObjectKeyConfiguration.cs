using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Maps <see cref="IssuedObjectKey"/>. There is deliberately no relation to the object: the
    /// row stays when the object goes.
    /// </summary>
    internal class IssuedObjectKeyConfiguration : IEntityTypeConfiguration<IssuedObjectKey>
    {
        /// <summary>
        /// Configures the entity.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<IssuedObjectKey> builder)
        {
            builder.ToTable("IssuedObjectKey");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Key).HasColumnName("Key").IsRequired().HasMaxLength(64);
            builder.HasIndex(x => x.Key).IsUnique();
            builder.Property(x => x.Created).HasColumnName("Created").IsRequired();
        }
    }
}
