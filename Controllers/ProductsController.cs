using lp.Interfaces;
using lp.Models;
using lp.Repositories;
using lp.Store;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace lp.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductsRepository _productsRepository;
    public ProductsController(IRepository<Product> productsRepository)
    {
        _productsRepository = (ProductsRepository)productsRepository;
    }


    [HttpPost]
    [Produces("application/json")]
    [SwaggerResponse(200, "Ok", typeof(ProductResponse))]
    [SwaggerResponse(409, "Conflict", typeof(void))]
    public ActionResult<ProductResponse> CreateProduct([FromBody] ProductRequest request)
    {
        // map to store model

        // check if a product with the same code exists; if yes return 409

        // create product in repository

        // map store model to response model

        throw new NotImplementedException();
    }

    [HttpGet]
    [Produces("application/json")]
    [SwaggerResponse(200, "Ok", typeof(List<ProductResponse>))]
    public ActionResult<List<ProductResponse>> GetProducts()
    {
        var products = _productsRepository.Get().ToList();

        var response = new List<ProductResponse>();

        foreach (var p in products)
        {
            var productResponse = new ProductResponse()
            {
                Id = p.Id,
                DateCreated = p.DateCreated,
                Code = p.Code,
                Description = p.Description
            };

            response.Add(productResponse);
        }

        return Ok(response);
    }


    [HttpGet]
    [Route("{id}")]
    [Produces("application/json")]
    [SwaggerResponse(200, "Ok", typeof(ProductResponse))]
    [SwaggerResponse(404, "NotFound", typeof(void))]
    public ActionResult<ProductResponse> GetProductById([FromRoute] Guid id)
    {
        // get the product from the repository; if no product return 404

        // map store model to response model

        throw new NotImplementedException();
    }
}