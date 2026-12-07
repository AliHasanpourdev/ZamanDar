using ZamanDar.Application.Common.Interfaces;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.Features.Tasks.Commands.Delete;

public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _context.Tasks.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, task);

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
