using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.TaskTags.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.TaskTags.Queries.GetAll;

public sealed class GetAllTaskTagsQueryHandler : IRequestHandler<GetAllTaskTagsQuery, List<TaskTagDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTaskTagsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskTagDto>> Handle(GetAllTaskTagsQuery request, CancellationToken cancellationToken)
    {
        return await _context.TaskTags
            .AsNoTracking()
            .Select(taskTag => new TaskTagDto
            {
                TaskId = taskTag.TaskId,
                TagId = taskTag.TagId,
            })
            .ToListAsync(cancellationToken);
    }
}
