namespace ZamanDar.Application.Features.TaskTags.Queries.GetAll.Dtos;

public sealed record TaskTagDto
{
    public int TaskId { get; init; }

    public int TagId { get; init; }
}
