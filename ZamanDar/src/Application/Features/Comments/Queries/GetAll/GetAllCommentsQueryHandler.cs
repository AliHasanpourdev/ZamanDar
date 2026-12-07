using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Comments.Queries.GetAll;

public sealed class GetAllCommentsQueryHandler : IRequestHandler<GetAllCommentsQuery, List<CommentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCommentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CommentDto>> Handle(GetAllCommentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Comments
            .AsNoTracking()
            .Select(comment => new CommentDto
            {
                Id = comment.Id,
                TaskId = comment.TaskId,
                AuthorId = comment.AuthorId,
                Body = comment.Body,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
            })
            .ToListAsync(cancellationToken);
    }
}
