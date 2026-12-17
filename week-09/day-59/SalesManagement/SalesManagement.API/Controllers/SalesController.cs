
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Enums;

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
                return NotFound(new
                {
                    message = "Sale not found."
                });

            return Ok(sale);
        }

        // GET: api/Sales/5/invoice
        [HttpGet("{id}/invoice")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var invoice = await _saleService.GetInvoiceByIdAsync(id);

            if (invoice == null)
                return NotFound(new
                {
                    message = "Invoice not found."
                });

            return Ok(invoice);
        }

        // POST: api/Sales
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSaleRequest request)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest(new
                {
                    message = "At least one product is required."
                });

            if (request.Discount < 0)
                return BadRequest(new
                {
                    message = "Discount cannot be negative."
                });

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
                return BadRequest(new
                {
                    message = "Invoice number is required."
                });

            if (request.CustomerId <= 0)
                return BadRequest(new
                {
                    message = "Please select a valid customer."
                });

            var sale = new Sale
            {
                InvoiceNumber = request.InvoiceNumber.Trim(),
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
                    UnitPrice = 0,
                    TotalPrice = 0
                }).ToList();

            var payments = (request.Payments ?? new List<CreateSalePaymentRequest>())
                .Select(payment => new SalePayment
                {
                    PaymentMethod = payment.PaymentMethod,
                    Amount = payment.Amount
                }).ToList();

            try
            {
                await _saleService.AddWithDetailsAsync(
                    sale,
                    saleDetails,
                    payments);

                return Ok(new
                {
                    message = "Sale created successfully.",
                    saleId = sale.Id,
                    invoiceNumber = sale.InvoiceNumber,
                    totalAmount = sale.TotalAmount,
                    discount = sale.Discount,
                    netAmount = sale.NetAmount,
                    paidAmount = sale.PaidAmount,
                    dueAmount = sale.DueAmount,
                    paymentStatus = sale.PaymentStatus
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

        // PUT: api/Sales/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSaleRequest request)
        {
            if (request == null)
                return BadRequest(new
                {
                    message = "Sale information is required."
                });

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
                return BadRequest(new
                {
                    message = "Invoice number is required."
                });

            if (request.CustomerId <= 0)
                return BadRequest(new
                {
                    message = "Please select a valid customer."
                });

            if (request.Discount < 0)
                return BadRequest(new
                {
                    message = "Discount cannot be negative."
                });

            try
            {
                var sale = await _saleService.GetByIdAsync(id);

                if (sale == null)
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });

                if (request.Discount > sale.TotalAmount)
                    return BadRequest(new
                    {
                        message = "Discount cannot be greater than total amount."
                    });

                sale.InvoiceNumber = request.InvoiceNumber.Trim();
                sale.CustomerId = request.CustomerId;
                sale.SaleDate = request.SaleDate;
                sale.Discount = request.Discount;
                sale.NetAmount = sale.TotalAmount - sale.Discount;
                sale.Notes = request.Notes;

                await _saleService.UpdateAsync(sale);

                return Ok(new
                {
                    message = "Sale updated successfully."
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

        // POST: api/Sales/5/payments
        [HttpPost("{id}/payments")]
        public async Task<IActionResult> AddPayment(
            int id,
            [FromBody] CreateSalePaymentRequest request)
        {
            if (request == null)
                return BadRequest(new
                {
                    message = "Payment information is required."
                });

            if (request.Amount <= 0)
                return BadRequest(new
                {
                    message = "Payment amount must be greater than zero."
                });

            try
            {
                var payment = new SalePayment
                {
                    PaymentMethod = request.PaymentMethod,
                    Amount = request.Amount
                };

                await _saleService.AddPaymentAsync(id, payment);

                var updatedSale =
                    await _saleService.GetDetailsByIdAsync(id);

                return Ok(new
                {
                    message = "Payment added successfully.",
                    saleId = id,
                    invoiceNumber = updatedSale?.InvoiceNumber,
                    netAmount = updatedSale?.NetAmount,
                    paidAmount = updatedSale?.PaidAmount,
                    dueAmount = updatedSale?.DueAmount,
                    paymentStatus = updatedSale?.PaymentStatus,
                    payments = updatedSale?.Payments
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Sale not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Sales/5/cancel
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(
            int id,
            [FromBody] CancelSaleRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.CancellationReason))
            {
                return BadRequest(new
                {
                    message = "Cancellation reason is required."
                });
            }

            try
            {
                await _saleService.CancelSaleAsync(
                    id,
                    request.CancellationReason);

                return Ok(new
                {
                    message = "Sale cancelled successfully. Stock restored."
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Sale not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }

    // CANCELLATION REQUEST
    public class CancelSaleRequest
    {
        public string CancellationReason { get; set; } = string.Empty;
    }
}
