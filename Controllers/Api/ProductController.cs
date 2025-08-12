using Microsoft.AspNetCore.Mvc;

namespace WebAppTest.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = ProductService.GetProducts();
            return Ok(products);
        }

        [HttpPost]
        public IActionResult AddProduct([FromBody] ProductData product)
        {
            Console.WriteLine($"Adding product: {product.Name}");
            ProductService.AddProduct(product);
            return Ok(product);
        }

        [HttpDelete("{name}")]
        public IActionResult RemoveProduct(string name)
        {
            var product = ProductService.GetProducts().FirstOrDefault(p => p.Name == name);
            if (product == null)
            {
                return NotFound();
            }

            ProductService.RemoveProduct(product);
            return NoContent();
        }
    }
}