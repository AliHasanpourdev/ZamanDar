using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Delete;

public sealed class DeleteProjectMemberCommandHandler : IRequestHandler<DeleteProjectMemberCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteProjectMemberCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _context.ProjectMembers.FindAsync([request.ProjectId, request.UserId], cancellationToken);
        Guard.Against.NotFound(request.ProjectId, member);

        _context.ProjectMembers.Remove(member);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
