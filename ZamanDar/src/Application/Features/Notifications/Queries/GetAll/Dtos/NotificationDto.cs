namespace ZamanDar.Application.Features.Notifications.Queries.GetAll.Dtos;

public sealed record NotificationDto
{
    public int Id { get; init; }

    public int UserId { get; init; }

    public string Type { get; init; } = string.Empty;

    public string? Payload { get; init; }

    public bool IsRead { get; init; }

    public DateTimeOffset CreatedAt { get; init; }
}
