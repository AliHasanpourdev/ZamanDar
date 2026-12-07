using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Projects.Queries.GetAll;

public sealed class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, List<ProjectDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProjectsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Projects
            .AsNoTracking()
            .Select(project => new ProjectDto
            {
                Id = project.Id,
                OwnerId = project.OwnerId,
                Name = project.Name,
                Description = project.Description,
                Color = project.Color,
                IsArchived = project.IsArchived,
                SortOrder = project.SortOrder,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt,
            })
            .ToListAsync(cancellationToken);
    }
}
