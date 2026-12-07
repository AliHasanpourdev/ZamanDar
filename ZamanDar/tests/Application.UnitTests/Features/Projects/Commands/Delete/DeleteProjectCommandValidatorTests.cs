using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Projects.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Delete;

public class DeleteProjectCommandValidatorTests
{
    private readonly DeleteProjectCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteProjectCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteProjectCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteProjectCommand.Id));
    }
}
