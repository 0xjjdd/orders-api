using Microsoft.AspNetCore.Mvc;
using OrdersApi.Models;
using OrdersApi.Services;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(OrderStore store) : ControllerBase
{
    [HttpGet]
    public IEnumerable<Order> GetAll() => store.All();

    [HttpGet("{id:int}")]
    public ActionResult<Order> GetById(int id)
    {
        var order = store.Find(id);
        return order is null ? NotFound() : order;
    }

    [HttpPost]
    public ActionResult<Order> Create(CreateOrderRequest request)
    {
        var order = store.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => store.Remove(id) ? NoContent() : NotFound();
}
