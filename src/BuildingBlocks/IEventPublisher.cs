namespace BuildingBlocks;

public interface IEventPublisher
{
    Task PublishAsync<T>(T @event);
}