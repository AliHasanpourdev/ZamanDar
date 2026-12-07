using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.UserSettings.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Delete;

public class DeleteUserSettingsCommandValidatorTests
{
    private readonly DeleteUserSettingsCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteUserSettingsCommand { UserId = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(new DeleteUserSettingsCommand { UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteUserSettingsCommand.UserId));
    }
}
