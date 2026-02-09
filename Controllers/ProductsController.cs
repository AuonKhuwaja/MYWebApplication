using Microsoft.AspNetCore.Mvc;
using MYWebApplication.Model;
using MYWebApplication.Service.Interface;

namespace MYWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        private IProductService _productService;
        public ProductsController(IProductService productService) {

            _productService = productService;
        }

        [HttpGet]
        [Route("GetAllProducts")]
        public IActionResult GetProducts()
        {
            var result = _productService.GetAllProducts();
            if(result != null)
            {
                return Ok(result);
            }
            return NotFound(); 
        }

        [HttpGet]
        [Route("products")]
        public IActionResult GetProductById(int id)
        {
           var result = _productService.GetProductById(id);
           if(result != null)
            {
                return Ok(result);
            }
            return NotFound(); 
        }
        [HttpPost("CreateProduct")]
        public IActionResult CreateProduct(Products product)
        {
            _productService.CreateProduct(product);
            return Ok();
        }
        [HttpDelete("DeleteProduct")]
        public IActionResult DeleteProduct(int id)
        {
            _productService.DeleteProduct(id);
            return Ok();
        }
        [HttpPost("UpdateProduct")]
        public IActionResult UpdateProduct(Products product)
        {
            _productService.UpdateProduct(product);

            return Ok();
        }
    }
}
