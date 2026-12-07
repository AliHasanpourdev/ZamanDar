namespace ZamanDar.Application.Features.UserSettings.Commands.Create;

public sealed record CreateUserSettingsCommand : IRequest<int>
{
    public required int UserId { get; init; }

    public string DefaultView { get; init; } = "list";

    public short WeekStart { get; init; }

    public string Theme { get; init; } = "system";

    public bool NotificationsEnabled { get; init; } = true;
}
