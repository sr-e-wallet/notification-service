using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;
using NotificationService.Domain.ValueObjects;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure.Services;

public class KafkaConsumerService : BackgroundService
{
    private readonly KafkaSettings _settings;
    private readonly INotificationMessageRepository _repository;
    private readonly Application.Interfaces.INotificationSender _notificationSender;
    private readonly ILogger<KafkaConsumerService> _logger;
    private readonly IConsumer<string, string> _consumer;

    public KafkaConsumerService(
        IOptions<KafkaSettings> settings,
        INotificationMessageRepository repository,
        Application.Interfaces.INotificationSender notificationSender,
        ILogger<KafkaConsumerService> logger)
    {
        _settings = settings.Value;
        _repository = repository;
        _notificationSender = notificationSender;
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        _consumer = new ConsumerBuilder<string, string>(config).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_settings.Topic);
        _logger.LogInformation("Kafka consumer started, subscribed to topic: {Topic}", _settings.Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    if (consumeResult?.Message?.Value != null)
                    {
                        await ProcessMessageAsync(consumeResult.Message.Value, stoppingToken);
                        _consumer.Commit(consumeResult);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming Kafka message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing Kafka message");
                }
            }
        }
        finally
        {
            _consumer.Close();
            _logger.LogInformation("Kafka consumer stopped");
        }
    }

    private async Task ProcessMessageAsync(string messageValue, CancellationToken cancellationToken)
    {
        try
        {
            var kafkaMessage = JsonConvert.DeserializeObject<KafkaNotificationMessage>(messageValue);
            if (kafkaMessage == null)
            {
                _logger.LogWarning("Failed to deserialize Kafka message");
                return;
            }

            _logger.LogInformation("Processing Kafka message for user {UserId}, type {Type}", 
                kafkaMessage.UserId, kafkaMessage.Type);

            // Classify message and determine channel
            var channel = ClassifyMessage(kafkaMessage);

            var recipient = new Recipient(
                kafkaMessage.UserId,
                kafkaMessage.Email,
                kafkaMessage.PhoneNumber,
                kafkaMessage.DeviceToken);

            var content = new NotificationContent(
                kafkaMessage.Title,
                kafkaMessage.Body,
                kafkaMessage.Data);

            var notification = new NotificationMessage(
                kafkaMessage.Type,
                channel,
                recipient,
                content,
                metadata: kafkaMessage.Metadata);

            await _repository.AddAsync(notification, cancellationToken);

            // Mark as pending and send
            notification.MarkAsPending();
            await _repository.UpdateAsync(notification, cancellationToken);

            // Send notification
            await _notificationSender.SendAsync(notification, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Kafka message: {Message}", messageValue);
        }
    }

    private NotificationChannel ClassifyMessage(KafkaNotificationMessage message)
    {
        // Strategy pattern for channel selection
        // Priority: Firebase > Email > SMS > WebSocket
        
        if (!string.IsNullOrEmpty(message.DeviceToken))
            return NotificationChannel.Firebase;

        if (!string.IsNullOrEmpty(message.Email))
            return NotificationChannel.Email;

        if (!string.IsNullOrEmpty(message.PhoneNumber))
            return NotificationChannel.SMS;

        // Default to WebSocket for real-time notifications
        return NotificationChannel.WebSocket;
    }

    public override void Dispose()
    {
        _consumer?.Dispose();
        base.Dispose();
    }
}

public class KafkaNotificationMessage
{
    public NotificationType Type { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? DeviceToken { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Dictionary<string, string>? Data { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}
