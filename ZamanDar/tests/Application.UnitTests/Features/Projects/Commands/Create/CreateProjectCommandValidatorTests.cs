using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Projects.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Create;

public class CreateProjectCommandValidatorTests
{
    private readonly CreateProjectCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_OwnerIdNotPositive_HasOwnerIdError()
    {
        var result = _validator.Validate(ValidCommand() with { OwnerId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectCommand.OwnerId));
    }

    [Test]
    public void Validate_BlankName_HasNameError()
    {
        var result = _validator.Validate(ValidCommand() with { Name = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectCommand.Name));
    }

    [Test]
    public void Validate_NameTooLong_HasNameError()
    {
        var result = _validator.Validate(ValidCommand() with { Name = new string('a', 151) });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectCommand.Name));
    }

    [Test]
    public void Validate_InvalidColor_HasColorError()
    {
        var result = _validator.Validate(ValidCommand() with { Color = "red" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectCommand.Color));
    }

    [Test]
    public void Validate_NullColor_IsValid()
    {
        var result = _validator.Validate(ValidCommand() with { Color = null });

        result.IsValid.ShouldBeTrue();
    }

    private static CreateProjectCommand ValidCommand() => new()
    {
        OwnerId = 1,
        Name = "Project",
    };
}
