
using Microsoft.EntityFrameworkCore;
using Orders.Infrastructure.Saga;

namespace Orders.Infrastructure.Persistence;

public partial class OrdersDbContext
{
    public DbSet<OrderStateData> OrderStates => Set<OrderStateData>();

}