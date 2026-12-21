
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // GET: api/Sales
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _saleService.GetAllWithDetailsAsync();

            return Ok(sales);
        }

        // GET: api/Sales/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _saleService.GetDetailsByIdAsync(id);

            if (sale == null)
                return NotFound(new { message = "Sale not found." });

            return Ok(sale);
        }

        // POST: api/Sales
        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest("At least one product is required.");
            }

            if (request.Discount < 0)
            {
                return BadRequest("Discount cannot be negative.");
            }

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
            {
                return BadRequest("Invoice number is required.");
            }

            if (request.CustomerId <= 0)
            {
                return BadRequest("Please select a valid customer.");
            }

            var sale = new Sale
            {
                InvoiceNumber = request.InvoiceNumber,
                CustomerId = request.CustomerId,
                SaleDate = request.SaleDate,
                Discount = request.Discount,
                Notes = request.Notes
            };

            // Do not calculate prices using client-submitted UnitPrice.
            // SaleService will use actual database SellingPrice.
            var saleDetails = request.Items.Select(item =>
                new SaleDetails
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = 0,
                    TotalPrice = 0
                }).ToList();

            try
            {
                await _saleService.AddWithDetailsAsync(sale, saleDetails);

                return Ok(new
                {
                    message = "Sale created successfully.",
                    saleId = sale.Id,
                    invoiceNumber = sale.InvoiceNumber,
                    totalAmount = sale.TotalAmount,
                    discount = sale.Discount,
                    netAmount = sale.NetAmount
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Sales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingSale = await _saleService.GetByIdAsync(id);

                if (existingSale == null)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                await _saleService.DeleteAsync(id);

                return Ok(new
                {
                    message = "Sale deleted and stock restored successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
