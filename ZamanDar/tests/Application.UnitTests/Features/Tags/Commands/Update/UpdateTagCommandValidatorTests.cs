using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tags.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Update;

public class UpdateTagCommandValidatorTests
{
    private readonly UpdateTagCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateTagCommand.Id));
    }

    [Test]
    public void Validate_BlankName_HasNameError()
    {
        var result = _validator.Validate(ValidCommand() with { Name = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateTagCommand.Name));
    }

    private static UpdateTagCommand ValidCommand() => new()
    {
        Id = 1,
        Name = "Tag",
    };
}
