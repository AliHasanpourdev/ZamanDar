using ZamanDar.Application.Common.Interfaces;
using ActivityLogEntity = ZamanDar.Domain.Entities.ActivityLog;

namespace ZamanDar.Application.Features.ActivityLog.Commands.Create;

public sealed class CreateActivityLogCommandHandler : IRequestHandler<CreateActivityLogCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateActivityLogCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateActivityLogCommand request, CancellationToken cancellationToken)
    {
        var activityLog = new ActivityLogEntity
        {
            UserId = request.UserId,
            EntityType = request.EntityType.Trim().ToLowerInvariant(),
            EntityId = request.EntityId,
            Action = request.Action.Trim().ToLowerInvariant(),
            Metadata = request.Metadata,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _context.ActivityLogs.Add(activityLog);
        await _context.SaveChangesAsync(cancellationToken);

        return activityLog.Id;
    }
}
