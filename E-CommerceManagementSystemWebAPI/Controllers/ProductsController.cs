using Microsoft.AspNetCore.Mvc;
using E_CommerceData;
using E_CommerceData.DTOs;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet()]
        public IActionResult GetAllProducts()
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var products = context.Products.Select(p=>new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable
            }).ToList();
            return Ok(products);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetProductById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var product = context.Products
                .Where(p=>p.Id==id).Select(p=>new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable
            }).FirstOrDefault();
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpGet("by-name/{name:string}")]
        public IActionResult GetProductByname(string name)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var product = context.Products
                .Where(p=>p.Name==name).Select(p=>new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable
            }).FirstOrDefault();
            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpGet("by-category/{categoryName:string}")]
        public IActionResult GetProductBycategory(string categoryName)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var products = context.Products
                .Where(a => a.Category.Name == categoryName).Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsAvailable = p.IsAvailable
                }).ToList();
            if(products.Count==0)
            {
                return NotFound();
            }
            return Ok(products);
        }
        [HttpGet("by-availability/{isAvailable:bool}")]
        public IActionResult GetProductByAvailability(bool isAvailable)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var products = context.Products
                .Where(a=>a.IsAvailable==isAvailable).Select(p=>new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable
            }).ToList();
            if (products.Count == 0)
            {
                return NotFound();
            }
            return Ok(products);
        }
        [HttpPost]
        public IActionResult CreateNewProduct(CreateProductDto productDto)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            bool categoryExists = context.Categories.Any(c => c.Id == productDto.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Category does not exist.");
            }

            var product = new E_CommerceData.Entities.Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                IsAvailable = productDto.IsAvailable,
                CategoryId = productDto.CategoryId
            };
            context.Products.Add(product);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, UpdateProductDto productDto)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var product = context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.StockQuantity = productDto.StockQuantity;
            product.IsAvailable = productDto.IsAvailable;
            context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProductById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var product = context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            context.Products.Remove(product);
            context.SaveChanges();
            return NoContent();
        }
    }
}
