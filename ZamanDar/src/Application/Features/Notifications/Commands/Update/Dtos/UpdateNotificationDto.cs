namespace ZamanDar.Application.Features.Notifications.Commands.Update.Dtos;

public sealed record UpdateNotificationDto
{
    public required string Type { get; init; }

    public string? Payload { get; init; }

    public bool IsRead { get; init; }
}
