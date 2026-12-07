namespace ZamanDar.Application.Features.ProjectMembers.Commands.Delete;

public sealed record DeleteProjectMemberCommand : IRequest<bool>
{
    public required int ProjectId { get; init; }

    public required int UserId { get; init; }
}
