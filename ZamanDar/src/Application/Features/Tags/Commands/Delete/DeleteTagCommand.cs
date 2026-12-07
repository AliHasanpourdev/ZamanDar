namespace ZamanDar.Application.Features.Tags.Commands.Delete;

public sealed record DeleteTagCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
