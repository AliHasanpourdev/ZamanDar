using System.Text.Json;

namespace ZamanDar.Application.Features.Notifications.Commands.Update;

public sealed class UpdateNotificationCommandValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Type).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Payload)
            .Must(BeValidJson)
            .When(x => !string.IsNullOrWhiteSpace(x.Payload))
            .WithMessage("'{PropertyName}' must be a valid JSON document.");
    }

    private static bool BeValidJson(string? payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return true;
        }

        try
        {
            using var document = JsonDocument.Parse(payload);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
