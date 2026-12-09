using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCategoryWebAPI.Data;
using ProductCategoryWebAPI.Model;
using ProductCategoryWebAPI.Models;

namespace ProductCategoryWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;

        private readonly AppDbContext _context;

        public ProductsController(ILogger<ProductsController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public List<Product> Get()
        {
            return _context.Products.ToList();
        }

        [HttpGet("{id}")]
        public Product? Get(int id)
        {
            return _context.Products
                .FirstOrDefault(x => x.Id == id);
        }

        [HttpPut]
        public Product Put(ProductAdd request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                CategoryId = request.CategoryId
            };

            _context.Products.Add(product);
            _context.SaveChanges();
            
            return product;
        }

        [HttpDelete]
        public IActionResult Delete(int productId)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == productId);
            if(product != null)
            {
                _context.Remove(product);
                _context.SaveChanges();

                return Ok();
            }
                return NotFound();
        }

        [HttpPatch]
        public IActionResult Patch(Product model)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == model.Id);
            if (product != null)
            {
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Stock = model.Stock;

                _context.Update(product);
                _context.SaveChanges();

                return Ok();
            }
            return NotFound();
        }

        [HttpPost]
        public List<Product> Post(string? Name, string? Description, int? categoryId)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(Name))
            {
                query = query.Where(x => x.Name == Name);
            }

            if (!string.IsNullOrEmpty(Description))
            {
                query = query.Where(x => x.Description == Description);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == categoryId.Value);
            }

            var products = query.ToList();

            return products;
        }
    }
}
