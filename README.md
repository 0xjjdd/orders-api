# Orders API

A small ASP.NET Core Web API that keeps orders in memory.

```sh
dotnet run --project src/OrdersApi
dotnet test
```

| Method | Path | |
|---|---|---|
| GET | `/api/orders` | all orders |
| GET | `/api/orders/{id}` | one order |
| POST | `/api/orders` | create an order |
| DELETE | `/api/orders/{id}` | remove an order |
