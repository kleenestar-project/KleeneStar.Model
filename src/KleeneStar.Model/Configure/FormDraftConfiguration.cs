using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="FormDraft"/>.
    /// </summary>
    internal class FormDraftConfiguration : IEntityTypeConfiguration<FormDraft>
    {
        /// <summary>
        /// Configures the entity type mapping for the FormDraft entity. Establishes:
        /// <list type="bullet">
        /// <item>FK <see cref="FormDraft.FormId"/> → <see cref="Form"/> (cascade delete - the
        /// draft of a deleted form has nothing left to be published onto).</item>
        /// <item>FK <see cref="FormDraft.UpdaterId"/> → <see cref="Identity"/> (set null -
        /// removing an account must not remove the structure it was drafting).</item>
        /// <item>A unique index on <see cref="FormDraft.FormId"/>, because the draft is the
        /// shared working copy of the form.</item>
        /// <item><see cref="FormDraft.Revision"/> as concurrency token, so two saves on top of
        /// the same revision cannot both be stored.</item>
        /// </list>
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<FormDraft> builder)
        {
            builder.ToTable("FormDraft");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.FormId)
                .HasColumnName("Form")
                .IsRequired();

            builder.HasOne(x => x.Form)
                .WithMany()
                .HasForeignKey(x => x.FormId)
                .HasPrincipalKey(f => f.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Content)
                .HasColumnName("Content")
                .IsRequired();

            builder.Property(x => x.Revision)
                .HasColumnName("Revision")
                .IsRequired()
                .IsConcurrencyToken();

            builder.Property(x => x.Created)
                .HasColumnName("Created")
                .IsRequired();

            builder.Property(x => x.Updated)
                .HasColumnName("Updated")
                .IsRequired();

            builder.Property(x => x.UpdaterId)
                .HasColumnName("Updater");

            builder.HasOne(x => x.Updater)
                .WithMany()
                .HasForeignKey(x => x.UpdaterId)
                .HasPrincipalKey(i => i.Id)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.FormId).IsUnique();
        }
    }
}
