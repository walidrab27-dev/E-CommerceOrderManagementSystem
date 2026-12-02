using E_CommerceData.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    public class CartItemDTO
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        [Precision(18,2)]
        public Decimal Price { get; set; }
    }
}
