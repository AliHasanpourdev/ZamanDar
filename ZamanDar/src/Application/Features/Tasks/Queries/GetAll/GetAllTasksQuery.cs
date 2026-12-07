using ZamanDar.Application.Features.Tasks.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Tasks.Queries.GetAll;

public sealed record GetAllTasksQuery : IRequest<List<TaskDto>>;
