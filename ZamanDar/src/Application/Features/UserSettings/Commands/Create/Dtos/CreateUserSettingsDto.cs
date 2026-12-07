namespace ZamanDar.Application.Features.UserSettings.Commands.Create.Dtos;

public sealed record CreateUserSettingsDto
{
    public string DefaultView { get; init; } = "list";

    public short WeekStart { get; init; }

    public string Theme { get; init; } = "system";

    public bool NotificationsEnabled { get; init; } = true;
}
