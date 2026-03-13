using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineRendelesiRendszerAPI.Models;
using OnlineRendelesiRendszerAPI.Models.DTOs;
using OnlineRendelesiRendszerAPI.Service;

namespace OnlineRendelesiRendszerAPI.Controllers {

    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase {
        private readonly IOrderService _service;

        public OrderController(IOrderService service) {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll() {
            var orders = await _service.GetAllOrders();
            return StatusCode(200, orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id) {
            var order = await _service.GetOrderById(id);
            if (order != null)
            {
                return StatusCode(200, order);
            }
            return StatusCode(404);
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateOrderDto dto) {
            var order = new Order {
                CustomerId = dto.CustomerId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            await _service.CreateOrder(order);
            return StatusCode(201, order);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id) {
            await _service.DeleteOrder(id);
            return StatusCode(204);
        }

        [HttpGet("details")]
        public async Task<ActionResult> GetWithDetails() {
            var details = await _service.GetOrdersWithDetails();
            return StatusCode(200, details);
        }
    }
}
