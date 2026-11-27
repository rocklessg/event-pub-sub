using EventManager;
using EventManager.Abstractions;

namespace EventManager.Tests;

public class BrokerTests
{
    [Fact]
    public void AssessmentSequence_BothSubscribersReceiveTenMessages_TotalTwenty()
    {
        var broker = new Broker<string>();
        var publisher = new Publisher<string>(broker);
        var subscriber1Log = new List<string>();
        var subscriber2Log = new List<string>();

        for (var i = 1; i <= 5; i++)
        {
            publisher.Publish($"Message {i}");
        }

        var subscriber1 = new Subscriber<string>(broker, subscriber1Log.Add, "Subscriber 1");
        Assert.True(subscriber1.Subscribe());

        for (var i = 6; i <= 10; i++)
        {
            publisher.Publish($"Message {i}");
        }

        var subscriber2 = new Subscriber<string>(broker, subscriber2Log.Add, "Subscriber 2");
        Assert.True(subscriber2.Subscribe());

        Assert.Equal(10, subscriber1Log.Count);
        Assert.Equal(10, subscriber2Log.Count);
        Assert.Equal(20, subscriber1Log.Count + subscriber2Log.Count);
        Assert.Equal(Enumerable.Range(1, 10).Select(i => $"Message {i}"), subscriber1Log);
        Assert.Equal(Enumerable.Range(1, 10).Select(i => $"Message {i}"), subscriber2Log);
    }

    [Fact]
    public void Subscribe_CalledTwice_IsNoOp()
    {
        var broker = new Broker<string>();
        var received = new List<string>();
        var subscriber = new Subscriber<string>(broker, received.Add);

        Assert.True(subscriber.Subscribe());
        Assert.False(subscriber.Subscribe());
        Assert.Equal(1, broker.SubscriberCount);

        broker.Publish("only-once-path");
        Assert.Single(received);
    }

    [Fact]
    public void Messages_AreProcessedInPublishOrder_AndOnlyOnce()
    {
        var broker = new Broker<string>();
        var received = new List<string>();
        var subscriber = new Subscriber<string>(broker, received.Add);
        subscriber.Subscribe();

        broker.Publish("a");
        broker.Publish("b");
        broker.Publish("c");

        Assert.Equal(["a", "b", "c"], received);
        Assert.Equal(3, subscriber.NextMessageIndex);
    }

    [Fact]
    public void MultipleSubscribers_MaintainIndependentCursors()
    {
        var broker = new Broker<string>();
        var first = new List<string>();
        var second = new List<string>();

        var subscriber1 = new Subscriber<string>(broker, first.Add, "one");
        subscriber1.Subscribe();
        broker.Publish("early");

        var subscriber2 = new Subscriber<string>(broker, second.Add, "two");
        subscriber2.Subscribe();
        broker.Publish("late");

        Assert.Equal(["early", "late"], first);
        Assert.Equal(["early", "late"], second);
        Assert.Equal(2, subscriber1.NextMessageIndex);
        Assert.Equal(2, subscriber2.NextMessageIndex);
    }

    [Fact]
    public void Unsubscribe_StopsFutureDeliveries_ButPreservesCursor()
    {
        var broker = new Broker<string>();
        var received = new List<string>();
        var subscriber = new Subscriber<string>(broker, received.Add);

        subscriber.Subscribe();
        broker.Publish("before-unsub");
        Assert.True(subscriber.Unsubscribe());
        Assert.False(subscriber.IsSubscribed);
        Assert.Equal(0, broker.SubscriberCount);

        broker.Publish("while-unsubscribed");
        Assert.Equal(["before-unsub"], received);
        Assert.Equal(1, subscriber.NextMessageIndex);

        Assert.True(subscriber.Subscribe());
        Assert.Equal(["before-unsub", "while-unsubscribed"], received);
        Assert.Equal(2, subscriber.NextMessageIndex);
    }

    [Fact]
    public void GenericBroker_SupportsNonStringPayloads()
    {
        var broker = new Broker<OrderPlaced>();
        var received = new List<OrderPlaced>();
        var publisher = new Publisher<OrderPlaced>(broker);
        var subscriber = new Subscriber<OrderPlaced>(broker, received.Add, "orders");

        subscriber.Subscribe();
        publisher.Publish(new OrderPlaced(42, 19.99m));

        Assert.Single(received);
        Assert.Equal(42, received[0].OrderId);
        Assert.Equal(19.99m, received[0].Amount);
    }

    [Fact]
    public void Publish_NullMessage_Throws()
    {
        var broker = new Broker<string>();
        Assert.Throws<ArgumentNullException>(() => broker.Publish(null!));
    }

    [Fact]
    public void ConcurrentPublish_DoesNotLoseMessagesOrDuplicateForSubscriber()
    {
        var broker = new Broker<int>();
        var received = new ConcurrentBag();
        var subscriber = new Subscriber<int>(broker, received.Add, "concurrent");
        subscriber.Subscribe();

        Parallel.For(0, 200, i => broker.Publish(i));

        Assert.Equal(200, received.Count);
        Assert.Equal(200, received.Distinct().Count());
        Assert.Equal(200, broker.MessageCount);
    }

    private sealed record OrderPlaced(int OrderId, decimal Amount);

    private sealed class ConcurrentBag
    {
        private readonly object _gate = new();
        private readonly List<int> _items = [];

        public void Add(int value)
        {
            lock (_gate)
            {
                _items.Add(value);
            }
        }

        public int Count
        {
            get
            {
                lock (_gate)
                {
                    return _items.Count;
                }
            }
        }

        public IEnumerable<int> Distinct()
        {
            lock (_gate)
            {
                return _items.Distinct().ToArray();
            }
        }
    }
}
