using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Infrastructure.Data.Configurations;

public sealed class TaskDependencyConfiguration : IEntityTypeConfiguration<TaskDependency>
{
    public void Configure(EntityTypeBuilder<TaskDependency> builder)
    {
        builder.ToTable("task_dependencies", table =>
            table.HasCheckConstraint("ck_task_dependencies_distinct", "task_id <> prerequisite_id"));
        builder.HasKey(dependency => new { dependency.TaskId, dependency.PrerequisiteId })
            .HasName("pk_task_dependencies");
        builder.Property(dependency => dependency.TaskId).HasColumnName("task_id");
        builder.Property(dependency => dependency.PrerequisiteId).HasColumnName("prerequisite_id");
        builder.HasIndex(dependency => dependency.PrerequisiteId).HasDatabaseName("ix_task_dependencies_prerequisite");
        builder.HasOne(dependency => dependency.Task).WithMany(task => task.Dependencies)
            .HasForeignKey(dependency => dependency.TaskId).HasConstraintName("fk_task_dependencies_task")
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(dependency => dependency.Prerequisite).WithMany()
            .HasForeignKey(dependency => dependency.PrerequisiteId).HasConstraintName("fk_task_dependencies_prerequisite")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
