using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.UserSettings.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Create;

public class CreateUserSettingsCommandValidatorTests
{
    private readonly CreateUserSettingsCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateUserSettingsCommand.UserId));
    }

    [Test]
    public void Validate_UnknownDefaultView_HasDefaultViewError()
    {
        var result = _validator.Validate(ValidCommand() with { DefaultView = "grid" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateUserSettingsCommand.DefaultView));
    }

    [Test]
    [TestCase((short)-1)]
    [TestCase((short)2)]
    public void Validate_WeekStartOutOfRange_HasWeekStartError(short weekStart)
    {
        var result = _validator.Validate(ValidCommand() with { WeekStart = weekStart });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateUserSettingsCommand.WeekStart));
    }

    [Test]
    public void Validate_BlankTheme_HasThemeError()
    {
        var result = _validator.Validate(ValidCommand() with { Theme = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateUserSettingsCommand.Theme));
    }

    private static CreateUserSettingsCommand ValidCommand() => new()
    {
        UserId = 1,
    };
}
