namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>project_members</c> table (composite primary key <c>(project_id, user_id)</c>).
/// </summary>
public class ProjectMember
{
    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public ProjectRole Role { get; set; } = ProjectRole.Editor;

    public Project Project { get; set; } = null!;
}
