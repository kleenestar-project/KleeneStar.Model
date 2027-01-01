using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Configures the intakes of incoming mail.
    /// </summary>
    internal class MailInboxConfiguration : IEntityTypeConfiguration<MailInbox>
    {
        /// <summary>
        /// Configures the entity type mapping.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<MailInbox> builder)
        {
            builder.ToTable("MailInbox");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.WorkspaceId).HasColumnName("Workspace").IsRequired();
            builder.Property(x => x.ClassId).HasColumnName("Class").IsRequired();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(64);
            builder.Property(x => x.Folder).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Address).HasMaxLength(320);
            builder.Property(x => x.OwnerId).HasColumnName("Owner");

            // an intake goes with its workspace and with the class it creates
            builder.HasOne<Workspace>()
                .WithMany()
                .HasForeignKey(x => x.WorkspaceId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Class>()
                .WithMany()
                .HasForeignKey(x => x.ClassId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => new { x.WorkspaceId, x.Name }).IsUnique();
        }
    }

    /// <summary>
    /// Configures the log of incoming mail. It holds ids without foreign keys: the log outlives
    /// what it wrote.
    /// </summary>
    internal class InboundMailConfiguration : IEntityTypeConfiguration<InboundMail>
    {
        /// <summary>
        /// Configures the entity type mapping.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<InboundMail> builder)
        {
            builder.ToTable("InboundMail");
            builder.HasKey(x => x.RawId);
            builder.Property(x => x.RawId).HasColumnName("Id").ValueGeneratedOnAdd();
            builder.Property(x => x.Id).HasColumnName("Guid").IsRequired().HasMaxLength(36);
            builder.Property(x => x.MessageId).IsRequired().HasMaxLength(512);
            builder.Property(x => x.Folder).HasMaxLength(256);
            builder.Property(x => x.Sender).HasMaxLength(320);
            builder.Property(x => x.Subject).HasMaxLength(998);
            builder.Property(x => x.Reason).HasMaxLength(512);
            builder.Property(x => x.Version).IsConcurrencyToken();

            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasIndex(x => x.MessageId).IsUnique();
            builder.HasIndex(x => new { x.State, x.NextAttempt });
            builder.HasIndex(x => new { x.Sender, x.Received });
        }
    }
}
