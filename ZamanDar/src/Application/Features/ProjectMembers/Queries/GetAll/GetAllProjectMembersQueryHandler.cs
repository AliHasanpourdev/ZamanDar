using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ProjectMembers.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.ProjectMembers.Queries.GetAll;

public sealed class GetAllProjectMembersQueryHandler
    : IRequestHandler<GetAllProjectMembersQuery, List<ProjectMemberDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProjectMembersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectMemberDto>> Handle(
        GetAllProjectMembersQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.ProjectMembers
            .AsNoTracking()
            .Select(member => new ProjectMemberDto
            {
                ProjectId = member.ProjectId,
                UserId = member.UserId,
                Role = member.Role,
            })
            .ToListAsync(cancellationToken);
    }
}
