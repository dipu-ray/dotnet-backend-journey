
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        // GET: api/Products/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            return Ok(product);
        }

        // POST: api/Products
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(new
                {
                    message = "Product name is required."
                });
            }

            if (string.IsNullOrWhiteSpace(product.ProductCode))
            {
                return BadRequest(new
                {
                    message = "Product code is required."
                });
            }

            if (product.PurchasePrice < 0 ||
                product.SellingPrice < 0 ||
                product.StockQuantity < 0)
            {
                return BadRequest(new
                {
                    message = "Price and stock cannot be negative."
                });
            }

            try
            {
                await _productService.AddAsync(product);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    new
                    {
                        message = "Product created successfully.",
                        id = product.Id
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Products/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new
                {
                    message = "Product ID mismatch."
                });
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(new
                {
                    message = "Product name is required."
                });
            }

            if (string.IsNullOrWhiteSpace(product.ProductCode))
            {
                return BadRequest(new
                {
                    message = "Product code is required."
                });
            }

            if (product.PurchasePrice < 0 ||
                product.SellingPrice < 0 ||
                product.StockQuantity < 0)
            {
                return BadRequest(new
                {
                    message = "Price and stock cannot be negative."
                });
            }

            try
            {
                await _productService.UpdateAsync(product);

                return Ok(new
                {
                    message = "Product updated successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Products/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteAsync(id);

                return Ok(new
                {
                    message = "Product deleted successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
