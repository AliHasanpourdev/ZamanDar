using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tasks.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Delete;

public class DeleteTaskCommandValidatorTests
{
    private readonly DeleteTaskCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteTaskCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteTaskCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteTaskCommand.Id));
    }
}
