using Microsoft.AspNetCore.Identity;
using ZamanDar.Domain.Entities;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Infrastructure.Identity;

/// <summary>
/// The application user. It is also the row of the <c>users</c> table, so the Identity key type is
/// <see cref="int"/> and starts at 1 just like every other table.
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public string? FullName { get; set; }

    public string? AvatarUrl { get; set; }

    public string Timezone { get; set; } = "UTC";

    public bool IsActive { get; set; } = true;

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public UserSettings? Settings { get; set; }

    public IList<Project> OwnedProjects { get; private set; } = new List<Project>();

    public IList<ProjectMember> ProjectMemberships { get; private set; } = new List<ProjectMember>();

    public IList<TaskEntity> CreatedTasks { get; private set; } = new List<TaskEntity>();

    public IList<TaskEntity> AssignedTasks { get; private set; } = new List<TaskEntity>();

    public IList<Tag> Tags { get; private set; } = new List<Tag>();

    public IList<Comment> Comments { get; private set; } = new List<Comment>();

    public IList<Attachment> Attachments { get; private set; } = new List<Attachment>();

    public IList<ActivityLog> ActivityLogs { get; private set; } = new List<ActivityLog>();

    public IList<Notification> Notifications { get; private set; } = new List<Notification>();
}
