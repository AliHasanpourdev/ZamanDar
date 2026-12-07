namespace ZamanDar.Application.Features.TaskTags.Commands.Create.Dtos;

public sealed record CreateTaskTagDto
{
    public required int TaskId { get; init; }

    public required int TagId { get; init; }
}
