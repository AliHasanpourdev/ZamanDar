using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Update.Dtos;

public sealed record UpdateProjectMemberDto
{
    public required ProjectRole Role { get; init; }
}
