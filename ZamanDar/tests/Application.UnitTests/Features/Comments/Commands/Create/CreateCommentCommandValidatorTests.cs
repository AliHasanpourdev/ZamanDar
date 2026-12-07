using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Comments.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Create;

public class CreateCommentCommandValidatorTests
{
    private readonly CreateCommentCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCommentCommand.TaskId));
    }

    [Test]
    public void Validate_AuthorIdNotPositive_HasAuthorIdError()
    {
        var result = _validator.Validate(ValidCommand() with { AuthorId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCommentCommand.AuthorId));
    }

    [Test]
    public void Validate_BlankBody_HasBodyError()
    {
        var result = _validator.Validate(ValidCommand() with { Body = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCommentCommand.Body));
    }

    private static CreateCommentCommand ValidCommand() => new()
    {
        TaskId = 1,
        AuthorId = 2,
        Body = "Body",
    };
}
