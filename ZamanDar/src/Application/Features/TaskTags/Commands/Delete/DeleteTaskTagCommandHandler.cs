using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.TaskTags.Commands.Delete;

public sealed class DeleteTaskTagCommandHandler : IRequestHandler<DeleteTaskTagCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteTaskTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTaskTagCommand request, CancellationToken cancellationToken)
    {
        var taskTag = await _context.TaskTags.FindAsync([request.TaskId, request.TagId], cancellationToken);
        Guard.Against.NotFound(request.TaskId, taskTag);

        _context.TaskTags.Remove(taskTag);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
