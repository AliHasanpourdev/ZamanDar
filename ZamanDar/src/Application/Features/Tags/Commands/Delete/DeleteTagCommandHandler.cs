using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Tags.Commands.Delete;

public sealed class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        var tag = await _context.Tags.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, tag);

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
