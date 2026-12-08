using Microsoft.EntityFrameworkCore;
using ZamanDar.Domain.Entities;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Project> Projects { get; }

    DbSet<ProjectMember> ProjectMembers { get; }

    DbSet<TaskEntity> Tasks { get; }
    DbSet<TaskDependency> TaskDependencies { get; }

    DbSet<Tag> Tags { get; }

    DbSet<TaskTag> TaskTags { get; }

    DbSet<Reminder> Reminders { get; }

    DbSet<Comment> Comments { get; }

    DbSet<Attachment> Attachments { get; }

    DbSet<ActivityLog> ActivityLogs { get; }

    DbSet<Notification> Notifications { get; }

    DbSet<UserSettings> UserSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
