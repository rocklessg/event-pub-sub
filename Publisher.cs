using EventManager.Abstractions;

namespace EventManager;

public class Publisher<T>(IBroker<T> broker) : IPublisher<T>
{
    public void Publish(T message) => broker.Publish(message);
}

public sealed class Publisher(IBroker<string> broker) : Publisher<string>(broker)
{
}
