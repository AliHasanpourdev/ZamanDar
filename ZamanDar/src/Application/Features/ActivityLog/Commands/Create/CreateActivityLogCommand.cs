namespace ZamanDar.Application.Features.ActivityLog.Commands.Create;

public sealed record CreateActivityLogCommand : IRequest<int>
{
    public required int UserId { get; init; }

    public required string EntityType { get; init; }

    public required int EntityId { get; init; }

    public required string Action { get; init; }

    public string? Metadata { get; init; }
}
