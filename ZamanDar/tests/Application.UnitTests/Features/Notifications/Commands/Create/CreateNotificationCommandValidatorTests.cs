using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Notifications.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Create;

public class CreateNotificationCommandValidatorTests
{
    private readonly CreateNotificationCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateNotificationCommand.UserId));
    }

    [Test]
    public void Validate_BlankType_HasTypeError()
    {
        var result = _validator.Validate(ValidCommand() with { Type = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateNotificationCommand.Type));
    }

    [Test]
    public void Validate_InvalidJsonPayload_HasPayloadError()
    {
        var result = _validator.Validate(ValidCommand() with { Payload = "{not json" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateNotificationCommand.Payload));
    }

    [Test]
    public void Validate_NullPayload_IsValid()
    {
        var result = _validator.Validate(ValidCommand() with { Payload = null });

        result.IsValid.ShouldBeTrue();
    }

    private static CreateNotificationCommand ValidCommand() => new()
    {
        UserId = 1,
        Type = "task_assigned",
    };
}
