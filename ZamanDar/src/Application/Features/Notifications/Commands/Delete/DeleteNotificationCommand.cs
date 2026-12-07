namespace ZamanDar.Application.Features.Notifications.Commands.Delete;

public sealed record DeleteNotificationCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
