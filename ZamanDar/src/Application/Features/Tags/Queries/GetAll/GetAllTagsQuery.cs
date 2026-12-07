using ZamanDar.Application.Features.Tags.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Tags.Queries.GetAll;

public sealed record GetAllTagsQuery : IRequest<List<TagDto>>;
