using ZamanDar.Application.Common.Interfaces;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;

namespace ZamanDar.Application.Features.UserSettings.Commands.Create;

public sealed class CreateUserSettingsCommandHandler : IRequestHandler<CreateUserSettingsCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateUserSettingsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = new UserSettingsEntity
        {
            UserId = request.UserId,
            DefaultView = request.DefaultView,
            WeekStart = request.WeekStart,
            Theme = request.Theme,
            NotificationsEnabled = request.NotificationsEnabled,
        };

        _context.UserSettings.Add(settings);
        await _context.SaveChangesAsync(cancellationToken);

        return settings.UserId;
    }
}
