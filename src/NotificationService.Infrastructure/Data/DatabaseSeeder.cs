using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;

namespace NotificationService.Infrastructure.Data;

public class DatabaseSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IServiceProvider serviceProvider, ILogger<DatabaseSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<INotificationChannelSettingRepository>();

        try
        {
            _logger.LogInformation("Seeding notification channel settings...");

            var existingSettings = await repository.GetAllAsync(cancellationToken);
            if (existingSettings.Any())
            {
                _logger.LogInformation("Channel settings already exist, skipping seed");
                return;
            }

            // Seed default channel settings
            var channels = new[]
            {
                new NotificationChannelSetting(
                    NotificationChannel.Firebase,
                    true,
                    new Dictionary<string, string>
                    {
                        { "credentialPath", "/app/firebase-credentials.json" },
                        { "projectId", "your-project-id" }
                    },
                    priority: 1),

                new NotificationChannelSetting(
                    NotificationChannel.Email,
                    true,
                    new Dictionary<string, string>
                    {
                        { "smtpServer", "smtp.gmail.com" },
                        { "smtpPort", "587" },
                        { "useSsl", "true" }
                    },
                    priority: 2),

                new NotificationChannelSetting(
                    NotificationChannel.SMS,
                    true,
                    new Dictionary<string, string>
                    {
                        { "provider", "Twilio" },
                        { "apiUrl", "https://api.twilio.com/2010-04-01/Accounts/{AccountSid}/Messages.json" }
                    },
                    priority: 3),

                new NotificationChannelSetting(
                    NotificationChannel.WebSocket,
                    true,
                    new Dictionary<string, string>
                    {
                        { "hubPath", "/notificationHub" }
                    },
                    priority: 4)
            };

            foreach (var channel in channels)
            {
                await repository.AddAsync(channel, cancellationToken);
                _logger.LogInformation("Seeded channel setting: {Channel}", channel.Channel);
            }

            _logger.LogInformation("Channel settings seeded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding channel settings");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
