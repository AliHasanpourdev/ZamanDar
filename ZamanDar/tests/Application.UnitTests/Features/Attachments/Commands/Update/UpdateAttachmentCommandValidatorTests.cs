using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Attachments.Commands.Update;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Update;

public class UpdateAttachmentCommandValidatorTests
{
    private readonly UpdateAttachmentCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateAttachmentCommand.Id));
    }

    [Test]
    public void Validate_BlankFileName_HasFileNameError()
    {
        var result = _validator.Validate(ValidCommand() with { FileName = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateAttachmentCommand.FileName));
    }

    [Test]
    public void Validate_NegativeSize_HasSizeBytesError()
    {
        var result = _validator.Validate(ValidCommand() with { SizeBytes = -1 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateAttachmentCommand.SizeBytes));
    }

    private static UpdateAttachmentCommand ValidCommand() => new()
    {
        Id = 1,
        FileName = "file.png",
        FileUrl = "https://example.com/file.png",
    };
}
