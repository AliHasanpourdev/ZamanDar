namespace ZamanDar.Application.Features.Projects.Commands.Create.Dtos;

public sealed record CreateProjectDto
{
    public required string Name { get; init; }

    public string? Description { get; init; }

    public string? Color { get; init; }
}
