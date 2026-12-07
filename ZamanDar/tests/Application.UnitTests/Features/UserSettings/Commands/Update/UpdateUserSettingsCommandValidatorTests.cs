using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.UserSettings.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Update;

public class UpdateUserSettingsCommandValidatorTests
{
    private readonly UpdateUserSettingsCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(ValidCommand() with { UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateUserSettingsCommand.UserId));
    }

    [Test]
    public void Validate_UnknownDefaultView_HasDefaultViewError()
    {
        var result = _validator.Validate(ValidCommand() with { DefaultView = "grid" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateUserSettingsCommand.DefaultView));
    }

    [Test]
    public void Validate_WeekStartOutOfRange_HasWeekStartError()
    {
        var result = _validator.Validate(ValidCommand() with { WeekStart = 2 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateUserSettingsCommand.WeekStart));
    }

    private static UpdateUserSettingsCommand ValidCommand() => new()
    {
        UserId = 1,
    };
}
