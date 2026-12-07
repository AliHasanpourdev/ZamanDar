using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Tags.Commands.Update;

public sealed class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        var tag = await _context.Tags.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, tag);

        tag.Name = request.Name.Trim();
        tag.Color = request.Color;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
