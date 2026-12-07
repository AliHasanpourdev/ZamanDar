using ZamanDar.Application.Features.ProjectMembers.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.ProjectMembers.Queries.GetAll;

public sealed record GetAllProjectMembersQuery : IRequest<List<ProjectMemberDto>>;
