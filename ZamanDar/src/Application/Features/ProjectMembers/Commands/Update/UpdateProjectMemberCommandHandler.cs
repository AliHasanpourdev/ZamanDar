using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Update;

public sealed class UpdateProjectMemberCommandHandler : IRequestHandler<UpdateProjectMemberCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateProjectMemberCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _context.ProjectMembers.FindAsync([request.ProjectId, request.UserId], cancellationToken);
        Guard.Against.NotFound(request.ProjectId, member);

        member.Role = request.Role;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
