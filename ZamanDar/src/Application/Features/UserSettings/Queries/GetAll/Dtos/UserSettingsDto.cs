namespace ZamanDar.Application.Features.UserSettings.Queries.GetAll.Dtos;

public sealed record UserSettingsDto
{
    public int UserId { get; init; }

    public string DefaultView { get; init; } = string.Empty;

    public short WeekStart { get; init; }

    public string Theme { get; init; } = string.Empty;

    public bool NotificationsEnabled { get; init; }
}
