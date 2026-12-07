namespace ZamanDar.Application.Features.Projects.Commands.Delete;

public sealed record DeleteProjectCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
