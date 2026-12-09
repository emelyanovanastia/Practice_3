using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCategoryWebAPI.Data;
using ProductCategoryWebAPI.Model;
using ProductCategoryWebAPI.Models;

namespace ProductCategoryWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoriesController : ControllerBase
    {

        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<Category> Get()
        {
            return _context.Categories.ToList();
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPost]
        public List<Category> Search(string? name)
        {
            var query = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var text = name.Trim();
                query = query.Where(category => category.Name.Contains(text));
            }

            return query.ToList();
        }

        [HttpPut]
        public IActionResult Create(Category model)
        {

            var category = new Category { Name = model.Name.Trim() };
            _context.Categories.Add(category);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPatch]
        public IActionResult Edit(Category model)
        {
            var category = _context.Categories.Find(model.Id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = model.Name.Trim();
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete]
        public IActionResult Delete(int categoryId)
        {
            var category = _context.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category != null)
            {
                _context.Remove(category);
                _context.SaveChanges();

                return Ok();
            }
            return NotFound();
        }
    }
}

