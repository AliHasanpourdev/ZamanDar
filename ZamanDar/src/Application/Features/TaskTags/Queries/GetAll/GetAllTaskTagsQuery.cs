using ZamanDar.Application.Features.TaskTags.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.TaskTags.Queries.GetAll;

public sealed record GetAllTaskTagsQuery : IRequest<List<TaskTagDto>>;
