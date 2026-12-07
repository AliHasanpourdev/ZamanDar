namespace ZamanDar.Application.Features.Notifications.Commands.Create.Dtos;

public sealed record CreateNotificationDto
{
    public required int UserId { get; init; }

    public required string Type { get; init; }

    public string? Payload { get; init; }
}
