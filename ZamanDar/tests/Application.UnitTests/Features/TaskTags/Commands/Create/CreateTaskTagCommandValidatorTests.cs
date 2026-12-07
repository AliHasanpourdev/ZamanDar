using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.TaskTags.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.TaskTags.Commands.Create;

public class CreateTaskTagCommandValidatorTests
{
    private readonly CreateTaskTagCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskTagCommand.TaskId));
    }

    [Test]
    public void Validate_TagIdNotPositive_HasTagIdError()
    {
        var result = _validator.Validate(ValidCommand() with { TagId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTaskTagCommand.TagId));
    }

    private static CreateTaskTagCommand ValidCommand() => new()
    {
        TaskId = 1,
        TagId = 2,
    };
}
