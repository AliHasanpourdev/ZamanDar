namespace ZamanDar.Application.Features.Projects.Commands.Create;

public sealed record CreateProjectCommand : IRequest<int>
{
    public required int OwnerId { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public string? Color { get; init; }
}
