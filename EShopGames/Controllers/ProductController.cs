using Microsoft.AspNetCore.Http;
using EShopService.Models;
using Microsoft.AspNetCore.Mvc;

namespace EShopService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> Products = new();

        private static int _nextId = 1;

        // GET - pobranie wszystkich produktow
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            var products = Products
                .Where(p => !p.Deleted)
                .ToList();

            return Ok(products);
        }

        // GET - pobranie produktu po ID
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = Products.FirstOrDefault(
                p => p.Id == id && !p.Deleted);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST - dodanie produktu
        [HttpPost]
        public ActionResult<Product> Create(Product product)
        {
            product.Id = _nextId++;
            product.CreatedAt = DateTime.UtcNow;
            product.CreatedBy = Guid.NewGuid();
            product.Deleted = false;
            product.UpdatedAt = null;
            product.UpdatedBy = null;

            Products.Add(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product);
        }

        // PUT - aktualizacja produktu
        [HttpPut("{id}")]
        public ActionResult<Product> Update(
            int id, Product updatedProduct)
        {
            var product = Products.FirstOrDefault(
                p => p.Id == id && !p.Deleted);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = updatedProduct.Name;
            product.Ean = updatedProduct.Ean;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;
            product.Sku = updatedProduct.Sku;
            product.Category = updatedProduct.Category;

            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = Guid.NewGuid();

            return Ok(product);
        }

        // DELETE - logiczne usuniecie produktu
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = Products.FirstOrDefault(
                p => p.Id == id && !p.Deleted);

            if (product == null)
            {
                return NotFound();
            }

            product.Deleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = Guid.NewGuid();

            return NoContent();
        }
    }
}