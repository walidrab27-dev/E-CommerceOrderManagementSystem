using E_CommerceData;
using E_CommerceData.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        [HttpGet("{customerId}")]
        public IActionResult GetCartByCustomerId(int customerId)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var cart = context.Carts.Include(a=>a.CartItems).ThenInclude(a=>a.Product).FirstOrDefault(c => c.CustomerId == customerId);
            if (cart == null)
                return NotFound();
            return Ok(cart);
        }
        [HttpGet("{id}/total")]
        public IActionResult GetCartTotal(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var cart = context.Carts.Include(a=>a.CartItems).ThenInclude(a=>a.Product).FirstOrDefault(c => c.CustomerId == id);
            if (cart == null)
                return NotFound();
            var total = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.Price);
            return Ok(new { Total = total });
        }
        [HttpPost]
        public IActionResult AddItem(int customerId, int productId , int quantity = 1)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();

            var product = context.Products.Find(productId);
            if (product == null)
                return NotFound("Product not found.");

            var cart = context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (cart == null)
                return NotFound("Cart not found.");

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.CustomerId,
                    ProductId = productId,
                    Quantity = quantity
                };
                cart.CartItems.Add(cartItem);
            }

            context.SaveChanges();
            return Ok("Item added to cart.");
        }
        [HttpPut("{customerId}/items/{productId}")]
        public IActionResult UpdateItem(int customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();

            var cartItem = context.CartItems
                .FirstOrDefault(ci => ci.CartId == customerId && ci.ProductId == productId);

            if (cartItem == null)
                return NotFound("Item not found in cart.");

            cartItem.Quantity = quantity;
            context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{customerId}/items/{productId}")]
        public IActionResult RemoveItem(int customerId, int productId)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();

            var cartItem = context.CartItems
                .FirstOrDefault(ci => ci.CartId == customerId && ci.ProductId == productId);

            if (cartItem == null)
                return NotFound("Item not found in cart.");

            context.CartItems.Remove(cartItem);
            context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{customerId}/clear")]
        public IActionResult ClearCart(int customerId)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();

            var cart = context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (cart == null)
                return NotFound("Cart not found.");

            if (cart.CartItems.Count == 0)
                return NoContent();

            context.CartItems.RemoveRange(cart.CartItems);
            context.SaveChanges();
            return NoContent();
        }
    }
}
