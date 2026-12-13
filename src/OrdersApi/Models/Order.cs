namespace OrdersApi.Models;

public record Order(int Id, string CustomerName, string ProductSku, int Quantity, DateTime CreatedAt);
