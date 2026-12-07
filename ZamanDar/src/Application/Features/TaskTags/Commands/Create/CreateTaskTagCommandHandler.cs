using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.TaskTags.Commands.Create;

public sealed class CreateTaskTagCommandHandler : IRequestHandler<CreateTaskTagCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public CreateTaskTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CreateTaskTagCommand request, CancellationToken cancellationToken)
    {
        _context.TaskTags.Add(new TaskTag
        {
            TaskId = request.TaskId,
            TagId = request.TagId,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
