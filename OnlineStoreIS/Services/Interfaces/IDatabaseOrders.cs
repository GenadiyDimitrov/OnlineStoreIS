using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseOrders
    {
        Task ChangeStatusAsync(Order order, OrderStatus status);
        Task PlaceNewOrderAsync(StoreUser user, IEnumerable<ProductClient> products);
        Task<Order?> TryGetOrderByIdAsync(int id);
        Task<Order?> TryGetOrderTracingByIdAsync(int id);
    }
}
