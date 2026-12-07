namespace ZamanDar.Application.Features.UserSettings.Commands.Update;

public sealed class UpdateUserSettingsCommandValidator : AbstractValidator<UpdateUserSettingsCommand>
{
    public UpdateUserSettingsCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.DefaultView)
            .NotEmpty()
            .Must(view => view is "list" or "kanban" or "calendar")
            .WithMessage("'{PropertyName}' must be one of: list, kanban, calendar.");
        RuleFor(x => x.WeekStart).InclusiveBetween((short)0, (short)1);
        RuleFor(x => x.Theme).NotEmpty().MaximumLength(20);
    }
}
