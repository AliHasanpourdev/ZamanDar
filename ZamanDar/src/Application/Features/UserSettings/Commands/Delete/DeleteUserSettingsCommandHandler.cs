using ZamanDar.Application.Common.Interfaces;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;

namespace ZamanDar.Application.Features.UserSettings.Commands.Delete;

public sealed class DeleteUserSettingsCommandHandler : IRequestHandler<DeleteUserSettingsCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteUserSettingsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _context.UserSettings.FindAsync([request.UserId], cancellationToken);
        Guard.Against.NotFound(request.UserId, settings);

        _context.UserSettings.Remove(settings);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
