using EventManager;

// Assessment demo sequence:
// 1) Broker + Publisher
// 2) Publish 5 messages (no subscribers yet)
// 3) Subscriber 1 subscribes (replays 1-5)
// 4) Publish 5 more messages (subscriber 1 receives 6-10 live)
// 5) Subscriber 2 subscribes (replays all 10)
// Expected: 20 console lines total.

var broker = new Broker();
var publisher = new Publisher(broker);

for (var i = 1; i <= 5; i++)
{
    publisher.Publish($"Message {i}");
}

var subscriber1 = new Subscriber(broker, "Subscriber 1");
subscriber1.Subscribe();

for (var i = 6; i <= 10; i++)
{
    publisher.Publish($"Message {i}");
}

var subscriber2 = new Subscriber(broker, "Subscriber 2");
subscriber2.Subscribe();

Console.WriteLine();
Console.WriteLine($"Done. Broker history={broker.MessageCount}, active subscribers={broker.SubscriberCount}.");
Console.WriteLine("Expected: 10 lines for Subscriber 1 + 10 lines for Subscriber 2 = 20 total.");
