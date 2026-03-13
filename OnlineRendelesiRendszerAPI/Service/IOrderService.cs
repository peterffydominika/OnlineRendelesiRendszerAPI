using OnlineRendelesiRendszerAPI.Models;
using OnlineRendelesiRendszerAPI.Models.DTOs;
using OnlineRendelesiRendszerAPI.Repositories;

namespace OnlineRendelesiRendszerAPI.Service {
    public interface IOrderService {
        Task<List<Order>> GetAllOrders();
        Task<Order?> GetOrderById(int id);
        Task CreateOrder(Order order);
        Task DeleteOrder(int id);
        Task<List<OrderWithDetailsDto>> GetOrdersWithDetails();
    }

    public class OrderService : IOrderService {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository) {
            _repository = repository;
        }

        public async Task<List<Order>> GetAllOrders() => await _repository.GetAllOrders();
        public async Task<Order?> GetOrderById(int id) => await _repository.GetOrderById(id);
        public async Task CreateOrder(Order order) => await _repository.CreateOrder(order);
        public async Task DeleteOrder(int id) => await _repository.DeleteOrder(id);
        public async Task<List<OrderWithDetailsDto>> GetOrdersWithDetails() => await _repository.GetOrdersWithDetails();
    }
}
