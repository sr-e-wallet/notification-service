namespace NotificationService.Infrastructure.Settings;

public class SmsSettings
{
    public string Provider { get; set; } = "Twilio"; // Twilio, Nexmo, etc.
    public string AccountSid { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string FromPhoneNumber { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
}
