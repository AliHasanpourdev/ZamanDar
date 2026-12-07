using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class TaskTagConfiguration : IEntityTypeConfiguration<TaskTag>
{
    public void Configure(EntityTypeBuilder<TaskTag> builder)
    {
        builder.ToTable("task_tags");

        builder.HasKey(t => new { t.TaskId, t.TagId });

        builder.Property(t => t.TaskId).HasColumnName("task_id");
        builder.Property(t => t.TagId).HasColumnName("tag_id");

        builder
            .HasOne(t => t.Task)
            .WithMany(t => t.Tags)
            .HasForeignKey(t => t.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(t => t.Tag)
            .WithMany(t => t.Tasks)
            .HasForeignKey(t => t.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => t.TagId).HasDatabaseName("ix_task_tags_tag");
    }
}
