namespace EventManager.Abstractions;

public interface IBroker<T>
{
    int MessageCount { get; }
    int SubscriberCount { get; }
    void Publish(T message);
    bool Subscribe(ISubscriber<T> subscriber);
    bool Unsubscribe(ISubscriber<T> subscriber);
}
