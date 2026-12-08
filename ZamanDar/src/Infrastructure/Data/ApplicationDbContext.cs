using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Native PostgreSQL enum types are configured through MapEnum in UseNpgsql
        // (see DependencyInjection), which also creates them during EnsureCreated.

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
