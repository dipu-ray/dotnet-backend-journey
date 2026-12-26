
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: api/Inventory
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _inventoryService.GetAllAsync();
            return Ok(transactions);
        }

        // GET: api/Inventory/product/3
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            try
            {
                var transactions =
                    await _inventoryService.GetByProductIdAsync(productId);

                return Ok(transactions);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // GET: api/Inventory/low-stock?threshold=10
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts(
            [FromQuery] decimal threshold = 10)
        {
            try
            {
                var products =
                    await _inventoryService.GetLowStockProductsAsync(threshold);

                return Ok(products);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Inventory/ledger?productId=3&fromDate=2026-12-01&toDate=2026-12-20
        [HttpGet("ledger")]
        public async Task<IActionResult> GetStockLedger(
            [FromQuery] int productId,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            try
            {
                var ledger = await _inventoryService.GetStockLedgerAsync(
                    productId,
                    fromDate,
                    toDate);

                return Ok(ledger);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Inventory/stock-in
        [HttpPost("stock-in")]
        public async Task<IActionResult> StockIn(
            [FromBody] InventoryRequest request)
        {
            try
            {
                await _inventoryService.StockInAsync(
                    request.ProductId,
                    request.Quantity,
                    request.Remarks);

                return Ok(new
                {
                    message = "Stock added successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Inventory/stock-out
        [HttpPost("stock-out")]
        public async Task<IActionResult> StockOut(
            [FromBody] InventoryRequest request)
        {
            try
            {
                await _inventoryService.StockOutAsync(
                    request.ProductId,
                    request.Quantity,
                    request.Remarks);

                return Ok(new
                {
                    message = "Stock removed successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Inventory/adjust
        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustStock(
            [FromBody] InventoryRequest request)
        {
            try
            {
                await _inventoryService.AdjustStockAsync(
                    request.ProductId,
                    request.Quantity,
                    request.Remarks);

                return Ok(new
                {
                    message = "Stock adjusted successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class InventoryRequest
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public string? Remarks { get; set; }
    }
}
