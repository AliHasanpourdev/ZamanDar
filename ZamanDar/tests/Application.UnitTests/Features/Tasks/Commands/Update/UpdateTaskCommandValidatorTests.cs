using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tasks.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Update;

public class UpdateTaskCommandValidatorTests
{
    private readonly UpdateTaskCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateTaskCommand.Id));
    }

    [Test]
    public void Validate_BlankTitle_HasTitleError()
    {
        var result = _validator.Validate(ValidCommand() with { Title = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateTaskCommand.Title));
    }

    [Test]
    public void Validate_PriorityOutOfRange_HasPriorityError()
    {
        var result = _validator.Validate(ValidCommand() with { Priority = 5 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateTaskCommand.Priority));
    }

    private static UpdateTaskCommand ValidCommand() => new()
    {
        Id = 1,
        Title = "Task",
        Priority = 2,
    };
}
