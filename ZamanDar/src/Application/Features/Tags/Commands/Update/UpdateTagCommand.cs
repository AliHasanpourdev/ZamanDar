namespace ZamanDar.Application.Features.Tags.Commands.Update;

public sealed record UpdateTagCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public string? Color { get; init; }
}
