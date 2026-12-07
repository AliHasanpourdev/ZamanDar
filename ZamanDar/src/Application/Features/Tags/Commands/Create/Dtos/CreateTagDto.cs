namespace ZamanDar.Application.Features.Tags.Commands.Create.Dtos;

public sealed record CreateTagDto
{
    public required string Name { get; init; }

    public string? Color { get; init; }
}
