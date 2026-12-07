using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Create.Dtos;

public sealed record CreateProjectMemberDto
{
    public required int ProjectId { get; init; }

    public required int UserId { get; init; }

    public ProjectRole Role { get; init; } = ProjectRole.Editor;
}
