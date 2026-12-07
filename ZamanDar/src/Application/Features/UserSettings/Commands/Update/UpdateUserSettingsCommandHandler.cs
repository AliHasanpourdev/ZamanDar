using ZamanDar.Application.Common.Interfaces;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;

namespace ZamanDar.Application.Features.UserSettings.Commands.Update;

public sealed class UpdateUserSettingsCommandHandler : IRequestHandler<UpdateUserSettingsCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserSettingsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _context.UserSettings.FindAsync([request.UserId], cancellationToken);
        Guard.Against.NotFound(request.UserId, settings);

        settings.DefaultView = request.DefaultView;
        settings.WeekStart = request.WeekStart;
        settings.Theme = request.Theme;
        settings.NotificationsEnabled = request.NotificationsEnabled;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
