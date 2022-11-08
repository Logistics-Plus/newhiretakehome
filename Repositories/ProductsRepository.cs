using lp.Interfaces;
using lp.Store;
using Microsoft.EntityFrameworkCore;

namespace lp.Repositories;

public class ProductsRepository : IRepository<Product>
{
    protected readonly Context _context;

    public ProductsRepository(Context context)
    {
        _context = context;
    }

    public Product Create(Product entity)
    {
        // add the product to the repository

        throw new NotImplementedException();
    }

    public ICollection<Product> Get()
    {
        // get the order by id from the repository

        return _context.Products
            .ToList();
    }

    public Product Get(Guid id)
    {
        // get the product by id from the repository

        throw new NotImplementedException();
    }

    public bool Exists(string code)
    {
        // check if a product with the provided code is already in use

        throw new NotImplementedException();
    }

}