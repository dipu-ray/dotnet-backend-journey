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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _saleService.GetAllAsync();
            return Ok(sales);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _saleService.GetByIdAsync(id);

            if (sale == null)
                return NotFound();

            return Ok(sale);
        }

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

            var sale = new Sale
            {
                InvoiceNumber = request.InvoiceNumber,
                CustomerId = request.CustomerId,
                SaleDate = request.SaleDate,
                Discount = request.Discount,
                Notes = request.Notes
            };

            var saleDetails = request.Items.Select(item =>
                new SaleDetails
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.Quantity * item.UnitPrice
                }).ToList();

            sale.TotalAmount = saleDetails.Sum(x => x.TotalPrice);
            sale.NetAmount = sale.TotalAmount - sale.Discount;

            if (sale.NetAmount < 0)
            {
                return BadRequest("Discount cannot exceed total amount.");
            }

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
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Sale sale)
        {
            if (id != sale.Id)
                return BadRequest();

            await _saleService.UpdateAsync(sale);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _saleService.DeleteAsync(id);
            return NoContent();
        }
    }
}