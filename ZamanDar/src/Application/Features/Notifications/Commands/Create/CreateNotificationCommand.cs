namespace ZamanDar.Application.Features.Notifications.Commands.Create;

public sealed record CreateNotificationCommand : IRequest<int>
{
    public required int UserId { get; init; }

    public required string Type { get; init; }

    public string? Payload { get; init; }
}
