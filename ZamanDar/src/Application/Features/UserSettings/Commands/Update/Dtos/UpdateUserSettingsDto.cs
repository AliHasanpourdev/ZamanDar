namespace ZamanDar.Application.Features.UserSettings.Commands.Update.Dtos;

public sealed record UpdateUserSettingsDto
{
    public string DefaultView { get; init; } = "list";

    public short WeekStart { get; init; }

    public string Theme { get; init; } = "system";

    public bool NotificationsEnabled { get; init; } = true;
}
