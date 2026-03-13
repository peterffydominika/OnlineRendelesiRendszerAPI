using OnlineRendelesiRendszerAPI.Models;
using OnlineRendelesiRendszerAPI.Models.DTOs;

namespace OnlineRendelesiRendszerAPI.Repositories {
    public interface IOrderRepository {
        Task<List<Order>> GetAllOrders();
        Task<Order?> GetOrderById(int id);
        Task CreateOrder(Order order);
        Task DeleteOrder(int id);
        Task<List<OrderWithDetailsDto>> GetOrdersWithDetails();
    }
}
