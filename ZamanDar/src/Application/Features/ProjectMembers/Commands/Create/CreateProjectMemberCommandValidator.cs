namespace ZamanDar.Application.Features.ProjectMembers.Commands.Create;

public sealed class CreateProjectMemberCommandValidator : AbstractValidator<CreateProjectMemberCommand>
{
    public CreateProjectMemberCommandValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.Role).IsInEnum();
    }
}
