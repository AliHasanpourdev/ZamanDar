using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.UserSettings.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.UserSettings.Queries.GetAll;

public sealed class GetAllUserSettingsQueryHandler
    : IRequestHandler<GetAllUserSettingsQuery, List<UserSettingsDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUserSettingsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserSettingsDto>> Handle(
        GetAllUserSettingsQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.UserSettings
            .AsNoTracking()
            .Select(settings => new UserSettingsDto
            {
                UserId = settings.UserId,
                DefaultView = settings.DefaultView,
                WeekStart = settings.WeekStart,
                Theme = settings.Theme,
                NotificationsEnabled = settings.NotificationsEnabled,
            })
            .ToListAsync(cancellationToken);
    }
}
