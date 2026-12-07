using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Reminders.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Delete;

public class DeleteReminderCommandValidatorTests
{
    private readonly DeleteReminderCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteReminderCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteReminderCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteReminderCommand.Id));
    }
}
