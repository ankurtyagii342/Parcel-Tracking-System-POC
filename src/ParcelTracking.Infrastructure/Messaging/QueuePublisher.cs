using Azure.Storage.Queues;
using System.Text;
using System.Text.Json;
using BuildingBlocks;

namespace ParcelTracking.Infrastructure.Messaging;

public class QueuePublisher : IEventPublisher
{
    private readonly QueueClient _queueClient;

    public QueuePublisher()
    {
        _queueClient = new QueueClient(
            "UseDevelopmentStorage=true",
            "scan-events-queue");

        _queueClient.CreateIfNotExists();
    }

    public async Task PublishAsync<T>(T @event)
    {
        var json = JsonSerializer.Serialize(@event);

        var base64 = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(json));

        await _queueClient.SendMessageAsync(base64);
    }
}