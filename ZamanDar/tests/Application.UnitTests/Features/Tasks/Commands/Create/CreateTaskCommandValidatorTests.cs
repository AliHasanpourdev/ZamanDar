using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tasks.Commands.Create;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Create;

public class CreateTaskCommandValidatorTests
{
    private readonly CreateTaskCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_ProjectIdNotPositive_HasProjectIdError()
    {
        var result = _validator.Validate(ValidCommand() with { ProjectId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.ProjectId));
    }

    [Test]
    public void Validate_BlankTitle_HasTitleError()
    {
        var result = _validator.Validate(ValidCommand() with { Title = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }

    [Test]
    [TestCase((short)0)]
    [TestCase((short)5)]
    public void Validate_PriorityOutOfRange_HasPriorityError(short priority)
    {
        var result = _validator.Validate(ValidCommand() with { Priority = priority });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.Priority));
    }

    [Test]
    public void Validate_UnknownStatus_HasStatusError()
    {
        var result = _validator.Validate(ValidCommand() with { Status = (TaskStatus)99 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.Status));
    }

    [Test]
    public void Validate_AssigneeIdNotPositive_HasAssigneeIdError()
    {
        var result = _validator.Validate(ValidCommand() with { AssigneeId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.AssigneeId));
    }

    [Test]
    public void Validate_RecurrenceRuleTooLong_HasRecurrenceRuleError()
    {
        var result = _validator.Validate(ValidCommand() with { RecurrenceRule = new string('r', 256) });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskCommand.RecurrenceRule));
    }

    private static CreateTaskCommand ValidCommand() => new()
    {
        ProjectId = 1,
        CreatorId = 2,
        Title = "Task",
        Priority = 2,
    };
}
