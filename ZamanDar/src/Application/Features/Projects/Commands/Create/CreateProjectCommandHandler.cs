using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Projects.Commands.Create;

public sealed class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var project = new Project
        {
            OwnerId = request.OwnerId,
            Name = request.Name.Trim(),
            Description = request.Description,
            Color = request.Color,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync(cancellationToken);

        return project.Id;
    }
}
