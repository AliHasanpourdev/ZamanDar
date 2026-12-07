using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Tags.Queries.GetAll;

public sealed class GetAllTagsQueryHandler : IRequestHandler<GetAllTagsQuery, List<TagDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTagsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TagDto>> Handle(GetAllTagsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Tags
            .AsNoTracking()
            .Select(tag => new TagDto
            {
                Id = tag.Id,
                UserId = tag.UserId,
                Name = tag.Name,
                Color = tag.Color,
            })
            .ToListAsync(cancellationToken);
    }
}
