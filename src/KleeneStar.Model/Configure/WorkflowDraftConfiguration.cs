using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KleeneStar.Model.Configure
{
    /// <summary>
    /// Entity Framework Core configuration for <see cref="WorkflowDraft"/>.
    /// </summary>
    internal class WorkflowDraftConfiguration : IEntityTypeConfiguration<WorkflowDraft>
    {
        /// <summary>
        /// Configures the entity type mapping for the WorkflowDraft entity. Establishes:
        /// <list type="bullet">
        /// <item>FK <see cref="WorkflowDraft.WorkflowId"/> → <see cref="Workflow"/> (cascade
        /// delete - the draft of a deleted workflow has nothing left to be published onto).</item>
        /// <item>FK <see cref="WorkflowDraft.UpdaterId"/> → <see cref="Identity"/> (set null -
        /// removing an account must not remove the workflow it was drafting).</item>
        /// <item>A unique index on <see cref="WorkflowDraft.WorkflowId"/>, because the draft is
        /// the shared working copy of the workflow.</item>
        /// <item><see cref="WorkflowDraft.Revision"/> as concurrency token, so two saves on top
        /// of the same revision cannot both be stored.</item>
        /// </list>
        /// </summary>
        /// <param name="builder">The builder used to configure the entity type.</param>
        public void Configure(EntityTypeBuilder<WorkflowDraft> builder)
        {
            builder.ToTable("WorkflowDraft");

            builder.HasKey(x => x.RawId);

            builder.Property(x => x.RawId)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Id)
                .HasColumnName("Guid")
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(x => x.WorkflowId)
                .HasColumnName("Workflow")
                .IsRequired();

            builder.HasOne(x => x.Workflow)
                .WithMany()
                .HasForeignKey(x => x.WorkflowId)
                .HasPrincipalKey(w => w.Id)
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

            builder.HasIndex(x => x.WorkflowId).IsUnique();
        }
    }
}
