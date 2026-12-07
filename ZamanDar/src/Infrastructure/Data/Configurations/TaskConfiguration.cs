using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Enums;
using ZamanDar.Infrastructure.Identity;
using TaskEntity = ZamanDar.Domain.Entities.Task;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
{
    public void Configure(EntityTypeBuilder<TaskEntity> builder)
    {
        builder.ToTable("tasks", table =>
        {
            table.HasCheckConstraint("ck_tasks_priority", "priority BETWEEN 1 AND 4");
            table.HasCheckConstraint("ck_tasks_color", "color IS NULL OR color ~ '^#[0-9A-Fa-f]{6}$'");
        });

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.ProjectId).HasColumnName("project_id");
        builder.Property(t => t.CreatorId).HasColumnName("creator_id");
        builder.Property(t => t.AssigneeId).HasColumnName("assignee_id");
        builder.Property(t => t.ParentTaskId).HasColumnName("parent_task_id");
        builder.Property(t => t.Title).HasColumnName("title").HasMaxLength(255);
        builder.Property(t => t.Description).HasColumnName("description");
        builder.Property(t => t.Color).HasColumnName("color").HasMaxLength(7);
        builder.Property(t => t.Status).HasColumnName("status").HasColumnType("task_status");
        builder.Property(t => t.Priority).HasColumnName("priority").HasColumnType("smallint");
        builder.Property(t => t.DueAt).HasColumnName("due_at");
        builder.Property(t => t.StartAt).HasColumnName("start_at");
        builder.Property(t => t.CompletedAt).HasColumnName("completed_at");
        builder.Property(t => t.SortOrder).HasColumnName("sort_order");
        builder.Property(t => t.RecurrenceRule).HasColumnName("recurrence_rule").HasMaxLength(255);
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(t => t.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // A creator is needed to keep the audit trail; users are deactivated instead of deleted.
        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.CreatedTasks)
            .HasForeignKey(t => t.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne(t => t.ParentTask)
            .WithMany(t => t.Subtasks)
            .HasForeignKey(t => t.ParentTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.ProjectId, t.Status }).HasDatabaseName("ix_tasks_project_status");
        builder.HasIndex(t => new { t.AssigneeId, t.DueAt }).HasDatabaseName("ix_tasks_assignee_due");
        builder.HasIndex(t => t.ParentTaskId).HasDatabaseName("ix_tasks_parent");
        builder
            .HasIndex(t => t.DueAt)
            .HasDatabaseName("ix_tasks_due_open")
            .HasFilter("status NOT IN ('done','cancelled')");
    }
}
