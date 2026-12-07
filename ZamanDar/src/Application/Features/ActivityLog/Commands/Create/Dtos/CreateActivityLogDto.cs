namespace ZamanDar.Application.Features.ActivityLog.Commands.Create.Dtos;

public sealed record CreateActivityLogDto
{
    public required string EntityType { get; init; }

    public required int EntityId { get; init; }

    public required string Action { get; init; }

    public string? Metadata { get; init; }
}
