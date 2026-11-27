namespace EventManager.Abstractions;

public interface IPublisher<T>
{
    void Publish(T message);
}
