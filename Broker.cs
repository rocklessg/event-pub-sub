using EventManager.Abstractions;

namespace EventManager;

public class Broker<T> : IBroker<T>
{
    private readonly object _gate = new();
    private readonly List<T> _messages = [];
    private readonly List<ISubscriber<T>> _subscribers = [];

    public int MessageCount
    {
        get
        {
            lock (_gate)
            {
                return _messages.Count;
            }
        }
    }

    public int SubscriberCount
    {
        get
        {
            lock (_gate)
            {
                return _subscribers.Count;
            }
        }
    }

    public void Publish(T message)
    {
        ArgumentNullException.ThrowIfNull(message);

        ISubscriber<T>[] snapshot;
        IReadOnlyList<T> history;

        lock (_gate)
        {
            _messages.Add(message);
            history = _messages.ToArray();
            snapshot = _subscribers.ToArray();
        }

        // Deliver outside the lock so a slow handler cannot block other publishes.
        foreach (var subscriber in snapshot)
        {
            subscriber.DeliverAvailable(history);
        }
    }

    public bool Subscribe(ISubscriber<T> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);

        IReadOnlyList<T> history;

        lock (_gate)
        {
            if (_subscribers.Contains(subscriber))
            {
                return false;
            }

            _subscribers.Add(subscriber);
            history = _messages.ToArray();
        }

        subscriber.DeliverAvailable(history);
        return true;
    }

    public bool Unsubscribe(ISubscriber<T> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);

        lock (_gate)
        {
            return _subscribers.Remove(subscriber);
        }
    }
}

public sealed class Broker : Broker<string>
{
}
