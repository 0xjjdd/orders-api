using OrdersApi.Models;

namespace OrdersApi.Services;

/// <summary>Keeps orders in memory for the lifetime of the app.</summary>
public class OrderStore
{
    private readonly List<Order> _orders =
    [
        new(1, "Ada Lovelace", "BOOK-001", 2, new DateTime(2026, 12, 1, 9, 30, 0, DateTimeKind.Utc)),
        new(2, "Alan Turing", "PEN-042", 10, new DateTime(2026, 12, 2, 14, 5, 0, DateTimeKind.Utc)),
    ];

    public IReadOnlyList<Order> All() => _orders;

    public Order? Find(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order Add(CreateOrderRequest request)
    {
        var id = _orders.Count + 1;
        var order = new Order(id, request.CustomerName, request.ProductSku, request.Quantity, DateTime.UtcNow);
        _orders.Add(order);
        return order;
    }

    public bool Remove(int id) => _orders.RemoveAll(o => o.Id == id) > 0;
}
