namespace ZamanDar.Application.Features.ProjectMembers.Commands.Delete;

public sealed class DeleteProjectMemberCommandValidator : AbstractValidator<DeleteProjectMemberCommand>
{
    public DeleteProjectMemberCommandValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}
