using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Services
{
    public class DatabaseOrders(StoreDbContext context) : IDatabaseOrders
    {
        public async Task<Order?> TryGetOrderByIdAsync(int id)
        {
            return await context.Orders
                 .Where(o => o.Id == id)
                 .Include(o => o.ProductsOrders)
                    .ThenInclude(po => po.Product)
                 .AsNoTracking()
                 .FirstOrDefaultAsync();
        }
        public async Task<Order?> TryGetOrderTracingByIdAsync(int id) => await context.Orders
                 .Where(o => o.Id == id)
                 .FirstOrDefaultAsync();
        public async Task PlaceNewOrderAsync(StoreUser user, IEnumerable<ProductClient> products)
        {
            await context.Orders
                .AddAsync(
                    new Order()
                    {
                        ClientId = user.Id,
                        Address = user.Address!,
                        Phone = user.PhoneNumber!,
                        Name = user.Fullname!,
                        AddedOn = DateTimeOffset.UtcNow,
                        Status = OrderStatus.Unconfirmed,
                        ProductsOrders = [.. products.Select(p => new ProductOrder()
                        {
                            ProductId = p.ProductId,
                            Quantity = p.Quantity
                        })],
                        Price = products.Sum(p => p.Product.Price * p.Quantity)
                    }
                );

            context.ProductsClients.RemoveRange(products);
            await context.SaveChangesAsync();
        }

        public async Task ChangeStatusAsync(Order order, OrderStatus status)
        {
            order.Status = status;
            await context.SaveChangesAsync();
        }
    }
}
