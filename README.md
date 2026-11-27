# Event Manager — in-memory publish/subscribe broker

.NET 10 console app implementing the take-home **Event Queue** assessment: an in-memory message broker with publisher/subscriber semantics, designed so Phase-2 extensions (topics, filters, async delivery) are straightforward.

## Run

```powershell
dotnet run --project .\EventManager.csproj
dotnet test .\EventManager.slnx
```

## Design highlights

| Concern | Approach |
|---|---|
| Storage | Append-only ordered history in `Broker<T>` |
| Types | Generic `T` (bonus: not limited to strings) |
| Contracts | `IBroker<T>`, `IPublisher<T>`, `ISubscriber<T>` |
| Delivery | Push notify + per-subscriber cursor |
| Subscribe once | Idempotent no-op on both subscriber and broker |
| Consume once | Cursor advances; never rewinds |
| Independent readers | Each `Subscriber<T>` owns `_nextMessageIndex` |
| Processing | Injectable `Action<T>` (not hard-coded to console) |
| Unsubscribe | Supported; cursor preserved for later re-subscribe |
| Concurrency | Broker + subscriber locks; handlers run outside locks |

