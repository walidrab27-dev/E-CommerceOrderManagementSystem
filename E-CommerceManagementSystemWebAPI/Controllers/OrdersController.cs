using E_CommerceData;
using E_CommerceData.DTOs;
using E_CommerceData.Entities;
using E_CommerceData.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet("by-customer/{customerId:int}")]
        public IActionResult GetAllOrdersByCustomerId(int customerId)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            bool customerExists = context.Customers.Any(c => c.Id == customerId);
            if (!customerExists)
            {
                return BadRequest("Customer does not exist.");
            }

            var orders = context.Orders.Where(a => a.CustomerId == customerId).Select(a=>new OrderDTO
            {
                Id = a.Id,
                OrderDate = a.OrderDate,
                Status = a.Status,
                TotalAmount = a.TotalAmount,
                CouponId = a.CouponId
            }).ToList();
            if (orders.Count == 0)
            {
                return NotFound();
            }
            return Ok(orders);
        }
        [HttpPut("{id}")]
        public IActionResult CancelOrderForCustomer(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var order = context.Orders.Find(id);
            if (order == null)
                return NotFound();
            if (order.Status != OrderStatus.Pending)
                return BadRequest("Only pending orders can be cancelled.");
            order.Status = OrderStatus.Cancelled;
            context.SaveChanges();
            return NoContent();
        }
        [HttpGet("by-orderStatus/{id:int}")]
        public IActionResult GetOrderStatusByOrderId(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var order = context.Orders.Find(id);
            if (order == null)
                return NotFound();
            return Ok(order.Status);
        }
        [HttpGet()]
        public IActionResult GetALlOrders()
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var orders = context.Orders.Select(o => new OrderDTO
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CustomerId = o.CustomerId,
                CouponId = o.CouponId
            }).ToList();
            return Ok(orders);
        }
        [HttpGet("by-id/{id:int}")]
        public IActionResult GetOrderById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var order = context.Orders.Where(a => a.Id == id).Select(o=>new OrderDTO
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CustomerId = o.CustomerId,
                CouponId = o.CouponId
            }).FirstOrDefault();
            if (order == null)
                return NotFound();
            return Ok(order);
        }
        [HttpPost]
        public IActionResult CreateOrder(CreateOrderDTO createOrderDTO)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var cart = context.Carts
        .Include(c => c.CartItems)
        .ThenInclude(ci => ci.Product)
        .FirstOrDefault(c => c.CustomerId == createOrderDTO.CustomerId);
            if (cart == null)
                return BadRequest("Cart not found.");
            if (cart.CartItems.Count == 0)
                return BadRequest("Cart is empty.");

            decimal totalAmount = 0;

            var orderItems = new List<OrderItem>();

            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                };
                totalAmount += orderItem.Quantity * orderItem.UnitPrice;
                orderItems.Add(orderItem);
            }
            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                TotalAmount = totalAmount,
                CustomerId = createOrderDTO.CustomerId,
                CouponId = createOrderDTO.CouponId,
                OrderItems = orderItems
            };
            context.Orders.Add(order);
            context.CartItems.RemoveRange(cart.CartItems);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id}/status")]
        public IActionResult UpdateOrderStatus (int id, UpdateOrderDTO updateOrderDTO)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var order = context.Orders.Find(id);
            if (order == null)
                return NotFound();
            order.Status = updateOrderDTO.Status;
            context.SaveChanges();
            return NoContent();
        }
    }
}
