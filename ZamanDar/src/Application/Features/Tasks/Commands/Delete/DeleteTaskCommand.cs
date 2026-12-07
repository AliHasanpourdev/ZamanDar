namespace ZamanDar.Application.Features.Tasks.Commands.Delete;

public sealed record DeleteTaskCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
