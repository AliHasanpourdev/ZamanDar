namespace ZamanDar.Application.Features.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandValidator : AbstractValidator<DeleteNotificationCommand>
{
    public DeleteNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
