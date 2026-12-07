namespace ZamanDar.Application.Features.TaskTags.Commands.Create;

public sealed record CreateTaskTagCommand : IRequest<bool>
{
    public required int TaskId { get; init; }

    public required int TagId { get; init; }
}
