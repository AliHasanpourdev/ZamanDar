using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Notifications.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Update;

public class UpdateNotificationCommandValidatorTests
{
    private readonly UpdateNotificationCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(ValidCommand() with { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateNotificationCommand.Id));
    }

    [Test]
    public void Validate_BlankType_HasTypeError()
    {
        var result = _validator.Validate(ValidCommand() with { Type = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateNotificationCommand.Type));
    }

    [Test]
    public void Validate_InvalidJsonPayload_HasPayloadError()
    {
        var result = _validator.Validate(ValidCommand() with { Payload = "{not json" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateNotificationCommand.Payload));
    }

    private static UpdateNotificationCommand ValidCommand() => new()
    {
        Id = 1,
        Type = "task_assigned",
    };
}
