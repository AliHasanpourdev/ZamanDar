namespace ZamanDar.Application.Features.Projects.Commands.Delete;

public sealed class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
