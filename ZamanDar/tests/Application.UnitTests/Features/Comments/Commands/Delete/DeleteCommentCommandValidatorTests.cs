using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Comments.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Delete;

public class DeleteCommentCommandValidatorTests
{
    private readonly DeleteCommentCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteCommentCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteCommentCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteCommentCommand.Id));
    }
}
