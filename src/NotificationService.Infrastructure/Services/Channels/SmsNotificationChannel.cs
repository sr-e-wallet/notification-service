using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Settings;
using System.Net.Http.Json;

namespace NotificationService.Infrastructure.Services.Channels;

public class SmsNotificationChannel : INotificationChannel
{
    private readonly SmsSettings _settings;
    private readonly ILogger<SmsNotificationChannel> _logger;
    private readonly HttpClient _httpClient;

    public SmsNotificationChannel(
        IOptions<SmsSettings> settings,
        ILogger<SmsNotificationChannel> logger,
        HttpClient httpClient)
    {
        _settings = settings.Value;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<bool> SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(message.Recipient.PhoneNumber))
            {
                _logger.LogWarning("Phone number is missing for notification {NotificationId}", message.Id);
                return false;
            }

            // Example for Twilio-like API
            var requestBody = new
            {
                From = _settings.FromPhoneNumber,
                To = message.Recipient.PhoneNumber,
                Body = $"{message.Content.Title}\n{message.Content.Body}"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, _settings.ApiUrl);
            request.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(
                System.Text.Encoding.ASCII.GetBytes($"{_settings.AccountSid}:{_settings.AuthToken}"))}");
            request.Content = JsonContent.Create(requestBody);

            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation("SMS sent successfully to {PhoneNumber}", message.Recipient.PhoneNumber);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS notification {NotificationId}", message.Id);
            return false;
        }
    }
}
