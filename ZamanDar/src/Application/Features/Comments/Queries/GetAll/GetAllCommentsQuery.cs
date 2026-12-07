using ZamanDar.Application.Features.Comments.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Comments.Queries.GetAll;

public sealed record GetAllCommentsQuery : IRequest<List<CommentDto>>;
