using NotificationService.Domain.Common;

namespace NotificationService.Domain.ValueObjects;

public class Recipient : ValueObject
{
    public string UserId { get; private set; }
    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? DeviceToken { get; private set; }

    private Recipient()
    {
        UserId = string.Empty;
    }

    public Recipient(string userId, string? email = null, string? phoneNumber = null, string? deviceToken = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        UserId = userId;
        Email = email;
        PhoneNumber = phoneNumber;
        DeviceToken = deviceToken;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return UserId;
        yield return Email;
        yield return PhoneNumber;
        yield return DeviceToken;
    }
}
