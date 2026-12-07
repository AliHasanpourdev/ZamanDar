namespace ZamanDar.Application.Features.TaskTags.Commands.Delete;

public sealed record DeleteTaskTagCommand : IRequest<bool>
{
    public required int TaskId { get; init; }

    public required int TagId { get; init; }
}
