using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Attachments.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Create;

public class CreateAttachmentCommandValidatorTests
{
    private readonly CreateAttachmentCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateAttachmentCommand.TaskId));
    }

    [Test]
    public void Validate_BlankFileName_HasFileNameError()
    {
        var result = _validator.Validate(ValidCommand() with { FileName = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateAttachmentCommand.FileName));
    }

    [Test]
    public void Validate_BlankFileUrl_HasFileUrlError()
    {
        var result = _validator.Validate(ValidCommand() with { FileUrl = " " });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateAttachmentCommand.FileUrl));
    }

    [Test]
    public void Validate_NegativeSize_HasSizeBytesError()
    {
        var result = _validator.Validate(ValidCommand() with { SizeBytes = -1 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateAttachmentCommand.SizeBytes));
    }

    [Test]
    public void Validate_MimeTypeTooLong_HasMimeTypeError()
    {
        var result = _validator.Validate(ValidCommand() with { MimeType = new string('m', 101) });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateAttachmentCommand.MimeType));
    }

    private static CreateAttachmentCommand ValidCommand() => new()
    {
        TaskId = 1,
        UploadedBy = 2,
        FileName = "file.png",
        FileUrl = "https://example.com/file.png",
    };
}
