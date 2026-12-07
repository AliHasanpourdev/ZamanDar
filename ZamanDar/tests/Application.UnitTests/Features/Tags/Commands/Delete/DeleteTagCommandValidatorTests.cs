using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tags.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Delete;

public class DeleteTagCommandValidatorTests
{
    private readonly DeleteTagCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteTagCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteTagCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteTagCommand.Id));
    }
}
