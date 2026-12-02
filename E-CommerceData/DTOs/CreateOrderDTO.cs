using E_CommerceData.Entities;
using E_CommerceData.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceData.DTOs
{
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public int? CouponId { get; set; }
    }
}
