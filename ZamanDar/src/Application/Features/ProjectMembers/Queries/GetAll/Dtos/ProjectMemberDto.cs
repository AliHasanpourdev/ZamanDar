using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.ProjectMembers.Queries.GetAll.Dtos;

public sealed record ProjectMemberDto
{
    public int ProjectId { get; init; }

    public int UserId { get; init; }

    public ProjectRole Role { get; init; }
}
