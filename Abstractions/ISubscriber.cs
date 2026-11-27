namespace EventManager.Abstractions;

public interface ISubscriber<T>
{
    bool IsSubscribed { get; }
    bool Subscribe();
    bool Unsubscribe();
    void DeliverAvailable(IReadOnlyList<T> messages);
}
