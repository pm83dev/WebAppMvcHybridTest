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
    }
}