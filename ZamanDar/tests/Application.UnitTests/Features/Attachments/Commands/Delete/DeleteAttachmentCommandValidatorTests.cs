using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Attachments.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Delete;

public class DeleteAttachmentCommandValidatorTests
{
    private readonly DeleteAttachmentCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteAttachmentCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteAttachmentCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteAttachmentCommand.Id));
    }
}
