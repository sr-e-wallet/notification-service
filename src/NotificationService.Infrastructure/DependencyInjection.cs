using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Data;
using NotificationService.Infrastructure.Persistence.Repositories;
using NotificationService.Infrastructure.Services;
using NotificationService.Infrastructure.Services.Channels;
using NotificationService.Infrastructure.Settings;
using StackExchange.Redis;

namespace NotificationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Settings
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDb"));
        services.Configure<RedisSettings>(configuration.GetSection("Redis"));
        services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));
        services.Configure<ElasticsearchSettings>(configuration.GetSection("Elasticsearch"));
        services.Configure<FirebaseSettings>(configuration.GetSection("Firebase"));
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<SmsSettings>(configuration.GetSection("Sms"));

        // Redis
        var redisConnection = configuration.GetSection("Redis:ConnectionString").Value ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));

        // Repositories
        services.AddScoped<INotificationMessageRepository, NotificationMessageRepository>();
        services.AddScoped<INotificationChannelSettingRepository, NotificationChannelSettingRepository>();

        // Services
        services.AddScoped<INotificationChannelSettingService, NotificationChannelSettingService>();
        services.AddScoped<INotificationSender, NotificationSender>();

        // Notification Channels
        services.AddScoped<FirebaseNotificationChannel>();
        services.AddScoped<EmailNotificationChannel>();
        services.AddScoped<SmsNotificationChannel>();
        services.AddHttpClient<SmsNotificationChannel>();

        // Background Services
        services.AddHostedService<KafkaConsumerService>();
        services.AddHostedService<DatabaseSeeder>();

        return services;
    }
}
