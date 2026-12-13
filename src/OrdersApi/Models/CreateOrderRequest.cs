using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Models;

public record CreateOrderRequest(
    [Required, StringLength(100)] string CustomerName,
    [Required, RegularExpression("^[A-Z]+-[0-9]{3}$")] string ProductSku,
    [Range(1, 100)] int Quantity);
