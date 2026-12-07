namespace ZamanDar.Application.Features.Projects.Commands.Update;

public sealed record UpdateProjectCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public string? Color { get; init; }
}
