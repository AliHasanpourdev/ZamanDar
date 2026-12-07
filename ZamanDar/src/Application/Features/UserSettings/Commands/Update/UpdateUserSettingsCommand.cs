namespace ZamanDar.Application.Features.UserSettings.Commands.Update;

public sealed record UpdateUserSettingsCommand : IRequest<bool>
{
    public required int UserId { get; init; }

    public string DefaultView { get; init; } = "list";

    public short WeekStart { get; init; }

    public string Theme { get; init; } = "system";

    public bool NotificationsEnabled { get; init; } = true;
}
