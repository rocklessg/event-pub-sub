using EventManager.Abstractions;

namespace EventManager;

public class Subscriber<T> : ISubscriber<T>
{
    private readonly IBroker<T> _broker;
    private readonly Action<T> _onMessage;
    private readonly object _gate = new();
    private int _nextMessageIndex;
    private bool _isSubscribed;

    public Subscriber(IBroker<T> broker, Action<T> onMessage, string? name = null)
    {
        ArgumentNullException.ThrowIfNull(broker);
        ArgumentNullException.ThrowIfNull(onMessage);

        _broker = broker;
        _onMessage = onMessage;
        Name = name ?? $"Subscriber-{Guid.NewGuid():N}"[..18];
    }

    public string Name { get; }

    public bool IsSubscribed
    {
        get
        {
            lock (_gate)
            {
                return _isSubscribed;
            }
        }
    }

    public int NextMessageIndex
    {
        get
        {
            lock (_gate)
            {
                return _nextMessageIndex;
            }
        }
    }

    public bool Subscribe()
    {
        lock (_gate)
        {
            if (_isSubscribed)
            {
                return false;
            }

            _isSubscribed = true;
        }

        return _broker.Subscribe(this);
    }

    public bool Unsubscribe()
    {
        lock (_gate)
        {
            if (!_isSubscribed)
            {
                return false;
            }

            _isSubscribed = false;
        }

        return _broker.Unsubscribe(this);
    }

    public void DeliverAvailable(IReadOnlyList<T> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);

        // Batch under lock, invoke outside — avoids deadlocking if a handler calls back into the broker.
        List<T> batch;

        lock (_gate)
        {
            if (!_isSubscribed)
            {
                return;
            }

            batch = [];
            while (_nextMessageIndex < messages.Count)
            {
                batch.Add(messages[_nextMessageIndex]);
                _nextMessageIndex++;
            }
        }

        foreach (var message in batch)
        {
            _onMessage(message);
        }
    }
}

public sealed class Subscriber : Subscriber<string>
{
    public Subscriber(IBroker<string> broker, Action<string> onMessage, string? name = null)
        : base(broker, onMessage, name)
    {
    }

    public Subscriber(IBroker<string> broker, string name)
        : base(broker, message => Console.WriteLine($"{name}: {message}"), name)
    {
    }
}
