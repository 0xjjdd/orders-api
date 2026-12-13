using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrdersApi.Models;

namespace OrdersApi.Tests;

public class OrdersApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_returns_the_seeded_orders()
    {
        var orders = await _client.GetFromJsonAsync<List<Order>>("/api/orders");

        Assert.Equal(2, orders!.Count);
    }

    [Fact]
    public async Task Get_unknown_order_returns_404()
    {
        var response = await _client.GetAsync("/api/orders/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_returns_201_with_the_new_order()
    {
        var request = new CreateOrderRequest("Grace Hopper", "MUG-007", 3);

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<Order>();
        Assert.Equal("Grace Hopper", order!.CustomerName);
        Assert.Equal(response.Headers.Location!.AbsolutePath, $"/api/orders/{order.Id}");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Create_rejects_a_quantity_out_of_range(int quantity)
    {
        var request = new CreateOrderRequest("Grace Hopper", "MUG-007", quantity);

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
