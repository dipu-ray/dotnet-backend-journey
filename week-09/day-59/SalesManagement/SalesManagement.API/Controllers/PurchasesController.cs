
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Enums;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchasesController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        // GET: api/Purchases
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var purchases = await _purchaseService.GetAllWithDetailsAsync();
            return Ok(purchases);
        }

        // GET: api/Purchases/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var purchase = await _purchaseService.GetDetailsByIdAsync(id);

            if (purchase == null)
                return NotFound(new
                {
                    message = "Purchase not found."
                });

            return Ok(purchase);
        }

        // GET: api/Purchases/5/invoice
        [HttpGet("{id}/invoice")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var invoice = await _purchaseService.GetInvoiceByIdAsync(id);

            if (invoice == null)
                return NotFound(new
                {
                    message = "Invoice not found."
                });

            return Ok(invoice);
        }

        // POST: api/Purchases
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePurchaseRequest request)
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

            if (request.SupplierId <= 0)
                return BadRequest(new
                {
                    message = "Please select a valid supplier."
                });

            var purchase = new Purchase
            {
                InvoiceNumber = request.InvoiceNumber.Trim(),
                SupplierId = request.SupplierId,
                PurchaseDate = request.PurchaseDate,
                Discount = request.Discount,
                Notes = request.Notes
            };

            var purchaseDetails = request.Items.Select(item =>
                new PurchaseDetails
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = 0
                }).ToList();

            var payments = (request.Payments ?? new List<CreatePurchasePaymentRequest>())
                .Select(payment => new PurchasePayment
                {
                    PaymentMethod = payment.PaymentMethod,
                    Amount = payment.Amount
                }).ToList();

            try
            {
                await _purchaseService.AddWithDetailsAsync(
                    purchase,
                    purchaseDetails,
                    payments);

                return Ok(new
                {
                    message = "Purchase created successfully.",
                    purchaseId = purchase.Id,
                    invoiceNumber = purchase.InvoiceNumber,
                    totalAmount = purchase.TotalAmount,
                    discount = purchase.Discount,
                    netAmount = purchase.NetAmount,
                    paidAmount = purchase.PaidAmount,
                    dueAmount = purchase.DueAmount,
                    paymentStatus = purchase.PaymentStatus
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

        // PUT: api/Purchases/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdatePurchaseRequest request)
        {
            if (request == null)
                return BadRequest(new
                {
                    message = "Purchase information is required."
                });

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
                return BadRequest(new
                {
                    message = "Invoice number is required."
                });

            if (request.SupplierId <= 0)
                return BadRequest(new
                {
                    message = "Please select a valid supplier."
                });

            if (request.Discount < 0)
                return BadRequest(new
                {
                    message = "Discount cannot be negative."
                });

            try
            {
                var purchase = await _purchaseService.GetByIdAsync(id);

                if (purchase == null)
                    return NotFound(new
                    {
                        message = "Purchase not found."
                    });

                if (request.Discount > purchase.TotalAmount)
                    return BadRequest(new
                    {
                        message = "Discount cannot be greater than total amount."
                    });

                purchase.InvoiceNumber = request.InvoiceNumber.Trim();
                purchase.SupplierId = request.SupplierId;
                purchase.PurchaseDate = request.PurchaseDate;
                purchase.Discount = request.Discount;
                purchase.NetAmount = purchase.TotalAmount - purchase.Discount;
                purchase.Notes = request.Notes;

                await _purchaseService.UpdateAsync(purchase);

                return Ok(new
                {
                    message = "Purchase updated successfully."
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Purchase not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/Purchases/5/payments
        [HttpPost("{id}/payments")]
        public async Task<IActionResult> AddPayment(
            int id,
            [FromBody] CreatePurchasePaymentRequest request)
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
                var payment = new PurchasePayment
                {
                    PaymentMethod = request.PaymentMethod,
                    Amount = request.Amount
                };

                await _purchaseService.AddPaymentAsync(id, payment);

                var updatedPurchase =
                    await _purchaseService.GetDetailsByIdAsync(id);

                return Ok(new
                {
                    message = "Payment added successfully.",
                    purchaseId = id,
                    invoiceNumber = updatedPurchase?.InvoiceNumber,
                    netAmount = updatedPurchase?.NetAmount,
                    paidAmount = updatedPurchase?.PaidAmount,
                    dueAmount = updatedPurchase?.DueAmount,
                    paymentStatus = updatedPurchase?.PaymentStatus,
                    payments = updatedPurchase?.Payments
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Purchase not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Purchases/5/cancel
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(
            int id,
            [FromBody] CancelPurchaseRequest request)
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
                await _purchaseService.CancelPurchaseAsync(
                    id,
                    request.CancellationReason);

                return Ok(new
                {
                    message = "Purchase cancelled successfully. Stock restored and supplier balance adjusted."
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Purchase not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }

    // CANCELLATION REQUEST
    public class CancelPurchaseRequest
    {
        public string CancellationReason { get; set; } = string.Empty;
    }
}
