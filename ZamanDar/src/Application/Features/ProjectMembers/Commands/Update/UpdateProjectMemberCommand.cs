using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Update;

public sealed record UpdateProjectMemberCommand : IRequest<bool>
{
    public required int ProjectId { get; init; }

    public required int UserId { get; init; }

    public required ProjectRole Role { get; init; }
}
