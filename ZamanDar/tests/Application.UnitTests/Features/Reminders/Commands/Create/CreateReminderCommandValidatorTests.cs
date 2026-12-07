using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Reminders.Commands.Create;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Create;

public class CreateReminderCommandValidatorTests
{
    private readonly CreateReminderCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_TaskIdNotPositive_HasTaskIdError()
    {
        var result = _validator.Validate(ValidCommand() with { TaskId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateReminderCommand.TaskId));
    }

    [Test]
    public void Validate_DefaultRemindAt_HasRemindAtError()
    {
        var result = _validator.Validate(ValidCommand() with { RemindAt = default });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateReminderCommand.RemindAt));
    }

    [Test]
    public void Validate_UnknownChannel_HasChannelError()
    {
        var result = _validator.Validate(ValidCommand() with { Channel = (ReminderChannel)99 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateReminderCommand.Channel));
    }

    private static CreateReminderCommand ValidCommand() => new()
    {
        TaskId = 1,
        RemindAt = DateTimeOffset.UtcNow.AddHours(1),
    };
}
