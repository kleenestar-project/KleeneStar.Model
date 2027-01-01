using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Configures the entity type mapping of the outbox of the mail plugin.
    /// </summary>
    internal class MailMessageConfiguration : IEntityTypeConfiguration<MailMessage>
    {
        /// <summary>
        /// Configures the entity type mapping for the MailMessage entity.
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<MailMessage> builder)
        {
            builder.ToTable("MailMessage");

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

            builder.Property(x => x.Key)
                .HasColumnName("Key")
                .HasMaxLength(256);

            // a writer records its mail once; a mail without key may be recorded twice (a unique
            // index admits several nulls in SQLite, and EF filters them out on SQL Server)
            builder.HasIndex(x => x.Key)
                .IsUnique();

            builder.Property(x => x.Recipients)
                .HasColumnName("Recipients")
                .IsRequired()
                .HasMaxLength(4096);

            builder.Property(x => x.Subject)
                .HasColumnName("Subject")
                .HasMaxLength(998);

            builder.Property(x => x.Body)
                .HasColumnName("Body");

            builder.Property(x => x.Source)
                .HasColumnName("Source")
                .HasMaxLength(64);

            builder.Property(x => x.WorkspaceId)
                .HasColumnName("Workspace");

            builder.Property(x => x.ObjectId)
                .HasColumnName("Object");

            builder.Property(x => x.State)
                .HasColumnName("State")
                .IsRequired();

            builder.Property(x => x.Attempts)
                .HasColumnName("Attempts");

            builder.Property(x => x.NextAttempt)
                .HasColumnName("NextAttempt");

            builder.Property(x => x.LockedBy)
                .HasColumnName("LockedBy")
                .HasMaxLength(128);

            builder.Property(x => x.LockedUntil)
                .HasColumnName("LockedUntil");

            // of two workers claiming one mail the second fails instead of sending it again
            builder.Property(x => x.Version)
                .HasColumnName("Version")
                .IsConcurrencyToken();

            builder.Property(x => x.LastError)
                .HasColumnName("LastError")
                .HasMaxLength(2048);

            builder.Property(x => x.Created)
                .HasColumnName("Created");

            builder.Property(x => x.Sent)
                .HasColumnName("Sent");

            // the worker reads the due mails
            builder.HasIndex(x => new { x.State, x.NextAttempt });
        }
    }
}
