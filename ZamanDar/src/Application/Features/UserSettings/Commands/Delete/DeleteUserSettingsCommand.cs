namespace ZamanDar.Application.Features.UserSettings.Commands.Delete;

public sealed record DeleteUserSettingsCommand : IRequest<bool>
{
    public required int UserId { get; init; }
}
