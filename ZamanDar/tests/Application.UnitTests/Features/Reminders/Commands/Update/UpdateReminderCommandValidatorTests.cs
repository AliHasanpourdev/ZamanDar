using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Reminders.Commands.Update;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Update;

public class UpdateReminderCommandValidatorTests
{
    private readonly UpdateReminderCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateReminderCommand.Id));
    }

    [Test]
    public void Validate_UnknownChannel_HasChannelError()
    {
        var result = _validator.Validate(ValidCommand() with { Channel = (ReminderChannel)99 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateReminderCommand.Channel));
    }

    private static UpdateReminderCommand ValidCommand() => new()
    {
        Id = 1,
        RemindAt = DateTimeOffset.UtcNow.AddHours(1),
    };
}
