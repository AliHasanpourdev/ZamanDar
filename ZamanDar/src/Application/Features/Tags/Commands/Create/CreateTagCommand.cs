namespace ZamanDar.Application.Features.Tags.Commands.Create;

public sealed record CreateTagCommand : IRequest<int>
{
    public required int UserId { get; init; }

    public required string Name { get; init; }

    public string? Color { get; init; }
}
