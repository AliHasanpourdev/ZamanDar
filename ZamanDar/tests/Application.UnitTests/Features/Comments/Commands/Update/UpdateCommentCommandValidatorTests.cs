using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Comments.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Update;

public class UpdateCommentCommandValidatorTests
{
    private readonly UpdateCommentCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateCommentCommand.Id));
    }

    [Test]
    public void Validate_BlankBody_HasBodyError()
    {
        var result = _validator.Validate(ValidCommand() with { Body = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateCommentCommand.Body));
    }

    private static UpdateCommentCommand ValidCommand() => new()
    {
        Id = 1,
        Body = "Body",
    };
}
