namespace ZamanDar.Application.Features.Projects.Queries.GetAll.Dtos;

public sealed record ProjectDto
{
    public int Id { get; init; }

    public int OwnerId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Color { get; init; }

    public bool IsArchived { get; init; }

    public int SortOrder { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }
}
