using Microsoft.AspNetCore.Mvc;
using E_CommerceData.Entities;
using E_CommerceData;
using E_CommerceData.DTOs;
using Microsoft.AspNetCore.Identity;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponsController : ControllerBase
    {
        [HttpGet()]
        public IActionResult GetAllCoupons()
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var coupons = context.Coupons.Select(c => new CouponDTO
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                ExpiryDate = c.ExpiryDate,
                IsActive = c.IsActive
            }).ToList();
            return Ok(coupons);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetCouponById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var coupon = context.Coupons.Where(c=>c.Id==id).Select(c => new CouponDTO
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                ExpiryDate = c.ExpiryDate,
                IsActive = c.IsActive
            }).FirstOrDefault();
            if (coupon == null)
                return NotFound();
            return Ok(coupon);
        }
        [HttpPost]
        public IActionResult CreateNewCoupon(CreateCouponDto createCouponDto)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            bool codeExists = context.Coupons.Any(c => c.Code == createCouponDto.Code);
            if (codeExists)
                return BadRequest("Coupon code already exists.");

            var coupon = new Coupon
            {
                Code = createCouponDto.Code,
                DiscountPercentage = createCouponDto.DiscountPercentage,
                ExpiryDate = createCouponDto.ExpiryDate,
                IsActive = createCouponDto.IsActive
            };
            context.Coupons.Add(coupon);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateCoupon(int id, UpdateCouponDto updateCouponDto)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var coupon = context.Coupons.Find(id);
            if (coupon == null)
                return NotFound();
            coupon.DiscountPercentage = updateCouponDto.DiscountPercentage;
            coupon.ExpiryDate = updateCouponDto.ExpiryDate;
            coupon.IsActive = updateCouponDto.IsActive;
            context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCoupon(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            bool isUsedInOrder = context.Orders.Any(o => o.CouponId == id);
            if (isUsedInOrder)
                return BadRequest("Cannot delete coupon because it has been used in an order.");

            var coupon = context.Coupons.Find(id);
            if (coupon == null)
                return NotFound();
            context.Coupons.Remove(coupon);
            context.SaveChanges();
            return NoContent();
        }
        [HttpGet("validate/{code}")]
        public IActionResult ValidateCoupon(string code)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var coupon = context.Coupons.FirstOrDefault(c=>c.Code==code);
            if (coupon == null)
                return NotFound();
            if (!coupon.IsActive)
                return BadRequest("Coupon is inactive.");
            if (coupon.ExpiryDate<DateTime.Now)
                return BadRequest("Coupon has expired.");
            return Ok(new
            {
                coupon.Code,
                coupon.DiscountPercentage,
                isValid = true
            });
        }
    }
}
