namespace ZamanDar.Application.Features.UserSettings.Commands.Delete;

public sealed class DeleteUserSettingsCommandValidator : AbstractValidator<DeleteUserSettingsCommand>
{
    public DeleteUserSettingsCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}
