using ZamanDar.Application.Features.Projects.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Projects.Queries.GetAll;

public sealed record GetAllProjectsQuery : IRequest<List<ProjectDto>>;
