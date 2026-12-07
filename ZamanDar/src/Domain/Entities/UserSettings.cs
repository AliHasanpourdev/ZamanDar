namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>user_settings</c> table. The user id is the primary key (1:1 with the users table).
/// </summary>
public class UserSettings
{
    public int UserId { get; set; }

    /// <summary>One of: list, kanban, calendar.</summary>
    public string DefaultView { get; set; } = "list";

    /// <summary>0 = Sunday, 1 = Monday.</summary>
    public short WeekStart { get; set; }

    public string Theme { get; set; } = "system";

    public bool NotificationsEnabled { get; set; } = true;
}
