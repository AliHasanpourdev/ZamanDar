namespace ZamanDar.Application.Features.Tags.Queries.GetAll.Dtos;

public sealed record TagDto
{
    public int Id { get; init; }

    public int UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Color { get; init; }
}
