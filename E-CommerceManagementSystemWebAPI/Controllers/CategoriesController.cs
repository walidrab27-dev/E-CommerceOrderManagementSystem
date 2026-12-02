using Microsoft.AspNetCore.Mvc;
using E_CommerceData.Entities;
using E_CommerceData;
using E_CommerceData.DTOs;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet()]
        public IActionResult GetAllCategories()
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var categories = context.Categories.Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();
            return Ok(categories);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetCategoryById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var category = context.Categories
                .Where(c => c.Id == id).Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        [HttpPost]
        public IActionResult CreateNewCategory(CreateCategoryDTO createCategoryDTO)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var category = new Category
            {
                Name = createCategoryDTO.Name,
                Description = createCategoryDTO.Description
            };
            context.Categories.Add(category);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateCategoryById(int id, UpdateCategoryDTO updateCategoryDTO)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var category = context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Description = updateCategoryDTO.Description;
            context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCategoryById(int id)
        {
            using E_CommerceManagementSystemContext context = new E_CommerceManagementSystemContext();
            var category = context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            bool hasProducts = context.Products.Any(p => p.CategoryId == id);
            if (hasProducts)
            {
                return BadRequest("Cannot delete category because it has associated products.");
            }
            context.Categories.Remove(category);
            context.SaveChanges();
            return NoContent();
        }
    }
}
