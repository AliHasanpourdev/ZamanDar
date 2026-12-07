namespace ZamanDar.Application.Features.Projects.Commands.Update.Dtos;

public sealed record UpdateProjectDto
{
    public required string Name { get; init; }

    public string? Description { get; init; }

    public string? Color { get; init; }
}
