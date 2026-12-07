using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.ProjectMembers.Commands.Create;

public sealed class CreateProjectMemberCommandHandler : IRequestHandler<CreateProjectMemberCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public CreateProjectMemberCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CreateProjectMemberCommand request, CancellationToken cancellationToken)
    {
        _context.ProjectMembers.Add(new ProjectMember
        {
            ProjectId = request.ProjectId,
            UserId = request.UserId,
            Role = request.Role,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
