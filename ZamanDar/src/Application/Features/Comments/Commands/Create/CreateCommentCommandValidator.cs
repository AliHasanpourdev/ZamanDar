namespace ZamanDar.Application.Features.Comments.Commands.Create;

public sealed class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.AuthorId).GreaterThan(0);
        RuleFor(x => x.Body).NotEmpty();
    }
}
