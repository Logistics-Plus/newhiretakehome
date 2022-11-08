using lp.Interfaces;
using lp.Models;
using lp.Repositories;
using lp.Store;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace lp.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersRepository _ordersRepository;
    public OrdersController(IRepository<Order> ordersRepository)
    {
        _ordersRepository = (OrdersRepository)ordersRepository;
    }

    [HttpPost]
    [Produces("application/json")]
    [SwaggerResponse(200, "Ok", typeof(OrderResponse))]
    [SwaggerResponse(409, "Conflict", typeof(void))]
    public ActionResult<OrderResponse> CreateOrder([FromBody] OrderRequest request)
    {
        // map to store model

        // check if an order with the same code exists; if yes return 409

        // create order in repository

        // map store model to response model

        throw new NotImplementedException();
    }

    [HttpGet]
    [Produces("application/json")]

    [SwaggerResponse(200, "Ok", typeof(List<OrderResponse>))]
    public ActionResult<List<OrderResponse>> GetOrders()
    {
        // get orders from repository

        // map store models to response models
        
        throw new NotImplementedException();
    }

    [HttpGet]
    [Route("{id}")]
    [Produces("application/json")]
    [SwaggerResponse(200, "Ok", typeof(OrderResponse))]
    [SwaggerResponse(404, "NotFound", typeof(void))]
    public ActionResult<OrderResponse> GetOrderById([FromRoute] Guid id)
    {
        // get the order from the repository; if no order return 404

        // map store model to response model

        throw new NotImplementedException();
    }
}