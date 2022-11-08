using lp.Interfaces;
using lp.Store;
using Microsoft.EntityFrameworkCore;

namespace lp.Repositories;

public class OrdersRepository : IRepository<Order>
{
    protected readonly Context _context;

    public OrdersRepository(Context context)
    {
        _context = context;
    }

    public Order Create(Order entity)
    {
        // add the order to the repository

        throw new NotImplementedException();

    }


    public ICollection<Order> Get()
    {
        // get orders from the repository
        
        throw new NotImplementedException();
    }

    public Order Get(Guid id)
    {
        // get the order by id from the repository

        throw new NotImplementedException();
    }

    public bool Exists(string code)
    {
        // check if an order with the provided code is already in use

        throw new NotImplementedException();
    }

}