using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.TaskTags.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.TaskTags.Commands.Delete;

public class DeleteTaskTagCommandValidatorTests
{
    private readonly DeleteTaskTagCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteTaskTagCommand { TaskId = 1, TagId = 2 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_TaskIdNotPositive_HasTaskIdError()
    {
        var result = _validator.Validate(new DeleteTaskTagCommand { TaskId = 0, TagId = 2 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteTaskTagCommand.TaskId));
    }

    [Test]
    public void Validate_TagIdNotPositive_HasTagIdError()
    {
        var result = _validator.Validate(new DeleteTaskTagCommand { TaskId = 1, TagId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteTaskTagCommand.TagId));
    }
}
