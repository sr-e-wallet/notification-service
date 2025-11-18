using FluentValidation;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Commands;

public class SendNotificationCommandValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Body)
            .NotEmpty()
            .WithMessage("Body is required")
            .MaximumLength(1000)
            .WithMessage("Body cannot exceed 1000 characters");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => x.Channel == NotificationChannel.Email && !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .When(x => x.Channel == NotificationChannel.SMS)
            .WithMessage("Phone number is required for SMS notifications");

        RuleFor(x => x.DeviceToken)
            .NotEmpty()
            .When(x => x.Channel == NotificationChannel.Firebase)
            .WithMessage("Device token is required for Firebase notifications");
    }
}
