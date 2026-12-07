namespace ZamanDar.Application.Features.Notifications.Commands.Update;

public sealed record UpdateNotificationCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string Type { get; init; }

    public string? Payload { get; init; }

    public bool IsRead { get; init; }
}
