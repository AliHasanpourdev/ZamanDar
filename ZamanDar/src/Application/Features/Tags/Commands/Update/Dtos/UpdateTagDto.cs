namespace ZamanDar.Application.Features.Tags.Commands.Update.Dtos;

public sealed record UpdateTagDto
{
    public required string Name { get; init; }

    public string? Color { get; init; }
}
