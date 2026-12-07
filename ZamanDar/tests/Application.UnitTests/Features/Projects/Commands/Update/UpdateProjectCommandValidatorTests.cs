using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Projects.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Update;

public class UpdateProjectCommandValidatorTests
{
    private readonly UpdateProjectCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateProjectCommand.Id));
    }

    [Test]
    public void Validate_BlankName_HasNameError()
    {
        var result = _validator.Validate(ValidCommand() with { Name = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateProjectCommand.Name));
    }

    [Test]
    public void Validate_InvalidColor_HasColorError()
    {
        var result = _validator.Validate(ValidCommand() with { Color = "red" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateProjectCommand.Color));
    }

    private static UpdateProjectCommand ValidCommand() => new()
    {
        Id = 1,
        Name = "Project",
    };
}
