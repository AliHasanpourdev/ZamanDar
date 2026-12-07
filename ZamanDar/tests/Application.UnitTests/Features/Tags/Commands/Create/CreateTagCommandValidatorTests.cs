using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tags.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Create;

public class CreateTagCommandValidatorTests
{
    private readonly CreateTagCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(ValidCommand() with { UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTagCommand.UserId));
    }

    [Test]
    public void Validate_BlankName_HasNameError()
    {
        var result = _validator.Validate(ValidCommand() with { Name = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTagCommand.Name));
    }

    [Test]
    public void Validate_InvalidColor_HasColorError()
    {
        var result = _validator.Validate(ValidCommand() with { Color = "#12345" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateTagCommand.Color));
    }

    private static CreateTagCommand ValidCommand() => new()
    {
        UserId = 1,
        Name = "Tag",
    };
}
