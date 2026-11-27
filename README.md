# Event Manager — in-memory publish/subscribe broker

.NET 10 console app implementing the take-home **Event Queue** assessment: an in-memory message broker with publisher/subscriber semantics, designed so Phase-2 extensions (topics, filters, async delivery) are straightforward.

## Run

```powershell
dotnet run --project .\EventManager.csproj
dotnet test .\EventManager.slnx
```

## Assessment demo

1. Create broker + publisher  
2. Publish messages 1–5 (no subscribers yet)  
3. Subscriber 1 subscribes → replays 1–5  
4. Publish messages 6–10 → Subscriber 1 receives live  
5. Subscriber 2 subscribes → replays all 10  

**Expected:** 20 log lines (10 per subscriber).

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

## Extension points (for the interview call)

- **Topics / channels** — map topic → broker or filter at subscribe time  
- **Async / background workers** — queue deliveries onto a channel or `Task`  
- **Ack / retry** — wrap handler and only advance cursor after success  
- **Retention** — compact history using `min(subscriber cursors)`  
- **Pull API** — expose `TryRead` using the same cursor model  
