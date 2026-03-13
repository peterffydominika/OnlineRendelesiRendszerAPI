namespace OnlineRendelesiRendszerAPI.Repositories {
    using Microsoft.EntityFrameworkCore;
    using OnlineRendelesiRendszerAPI.Models;
    using OnlineRendelesiRendszerAPI.Models.DTOs;

    public class OrderRepository : IOrderRepository {
        private readonly WebShopDbContext _context;

        public OrderRepository(WebShopDbContext context) {
            _context = context;
        }

        public async Task<List<Order>> GetAllOrders()
            => await _context.Orders.ToListAsync();

        public async Task<Order?> GetOrderById(int id)
            => await _context.Orders.FindAsync(id);

        public async Task CreateOrder(Order order) {
            order.OrderDate = DateTime.Now;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrder(int id) {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<OrderWithDetailsDto>> GetOrdersWithDetails() {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .Select(o => new OrderWithDetailsDto {
                    Id = o.Id,
                    OrderDate = (DateTime)o.OrderDate,
                    CustomerName = o.Customer.Name,
                    ProductName = o.Product.Name,
                    Quantity = (int)o.Quantity
                })
                .ToListAsync();
        }
    }
}
