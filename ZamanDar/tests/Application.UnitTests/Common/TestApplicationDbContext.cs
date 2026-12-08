using Microsoft.EntityFrameworkCore;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.UnitTests.Common;

internal sealed class TestApplicationDbContext : DbContext, IApplicationDbContext
{
    public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();
    public DbSet<TaskDependency> TaskDependencies => Set<TaskDependency>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<TaskTag> TaskTags => Set<TaskTag>();

    public DbSet<Reminder> Reminders => Set<Reminder>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<Attachment> Attachments => Set<Attachment>();

    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<UserSettings> UserSettings => Set<UserSettings>();

    public static TestApplicationDbContext Create() =>
        new(new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectMember>().HasKey(member => new { member.ProjectId, member.UserId });
        modelBuilder.Entity<TaskTag>().HasKey(taskTag => new { taskTag.TaskId, taskTag.TagId });
        modelBuilder.Entity<TaskDependency>().HasKey(link => new { link.TaskId, link.PrerequisiteId });
        modelBuilder.Entity<TaskDependency>().HasOne(link => link.Task).WithMany(task => task.Dependencies)
            .HasForeignKey(link => link.TaskId);
        modelBuilder.Entity<TaskDependency>().HasOne(link => link.Prerequisite).WithMany()
            .HasForeignKey(link => link.PrerequisiteId);
        modelBuilder.Entity<UserSettings>().HasKey(settings => settings.UserId);

        base.OnModelCreating(modelBuilder);
    }
}
