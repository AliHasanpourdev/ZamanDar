using ZamanDar.Application.Features.UserSettings.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.UserSettings.Queries.GetAll;

public sealed record GetAllUserSettingsQuery : IRequest<List<UserSettingsDto>>;
