
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.BLL.Exceptions;
using SalesManagement.BLL.Services;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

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
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _saleService.GetAllWithDetailsAsync();
            return Ok(sales);
        }

        // GET: api/Sales/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });
            }

            var sale = await _saleService.GetDetailsByIdAsync(id);

            if (sale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            return Ok(sale);
        }

        // POST: api/Sales
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(CreateSaleRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest(new
                {
                    message = "At least one product is required."
                });
            }

            if (request.Discount < 0)
            {
                return BadRequest(new
                {
                    message = "Discount cannot be negative."
                });
            }

            if (request.AdvanceAmount < 0)
            {
                return BadRequest(new
                {
                    message = "Advance amount cannot be negative."
                });
            }

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
            {
                return BadRequest(new
                {
                    message = "Invoice number is required."
                });
            }

            if (request.CustomerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Please select a valid customer."
                });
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
                    UnitPrice = 0,
                    TotalPrice = 0
                }).ToList();

            try
            {
                await _saleService.AddWithDetailsAsync(
                    sale,
                    saleDetails,
                    request.AdvanceAmount
                );

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = sale.Id },
                    new
                    {
                        message = "Sale created successfully.",
                        saleId = sale.Id,
                        invoiceNumber = sale.InvoiceNumber,
                        totalAmount = sale.TotalAmount,
                        discount = sale.Discount,
                        netAmount = sale.NetAmount,
                        advanceAdjustedAmount = request.AdvanceAmount
                    }
                );
            }
            catch (DuplicateInvoiceException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Sale could not be saved because of a database constraint conflict."
                });
            }
        }

        // PUT: api/Sales/5/notes
        [HttpPut("{id}/notes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateNotes(
            int id,
            UpdateSaleNotesRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });
            }

            var existingSale = await _saleService.GetByIdAsync(id);

            if (existingSale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            var sale = new Sale
            {
                Id = id,
                InvoiceNumber = existingSale.InvoiceNumber,
                CustomerId = existingSale.CustomerId,
                SaleDate = existingSale.SaleDate,
                TotalAmount = existingSale.TotalAmount,
                Discount = existingSale.Discount,
                NetAmount = existingSale.NetAmount,
                Notes = request.Notes
            };

            try
            {
                await _saleService.UpdateAsync(sale);

                var updatedSale =
                    await _saleService.GetDetailsByIdAsync(id);

                return Ok(new
                {
                    message = "Sale notes updated successfully.",
                    sale = updatedSale
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Sale notes could not be updated because of a database conflict."
                });
            }
        }

        // POST: api/Sales/5/payment
        [HttpPost("{id}/payment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddPayment(
            int id,
            CreateSalePaymentRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });
            }

            var existingSale = await _saleService.GetByIdAsync(id);

            if (existingSale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            try
            {
                var paymentAdded =
                    await _saleService.AddPaymentAsync(id, request);

                if (!paymentAdded)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                var updatedSale =
                    await _saleService.GetDetailsByIdAsync(id);

                if (updatedSale == null)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                return Ok(new
                {
                    message = "Sale payment recorded successfully.",
                    sale = updatedSale
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Payment could not be saved because of a database conflict."
                });
            }
        }

        // =====================================================
        // SALE RETURN
        // =====================================================

        // POST: api/Sales/return
        [HttpPost("return")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateReturn(
            CreateSaleReturnRequestDto request)
        {
            try
            {
                var result =
                    await _saleService.CreateReturnAsync(request);

                return CreatedAtAction(
                    nameof(GetReturnById),
                    new { returnId = result.Id },
                    new
                    {
                        message = "Sale return created successfully.",
                        saleReturn = result
                    });
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains(
                    "not found",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new
                    {
                        message = ex.Message
                    });
                }

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Sale return could not be saved because of a database conflict."
                });
            }
        }

        // GET: api/Sales/5/returns
        [HttpGet("{saleId}/returns")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReturnsBySaleId(int saleId)
        {
            try
            {
                var returns =
                    await _saleService.GetReturnsBySaleIdAsync(saleId);

                return Ok(returns);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains(
                    "not found",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new
                    {
                        message = ex.Message
                    });
                }

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/Sales/returns/5
        [HttpGet("returns/{returnId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReturnById(int returnId)
        {
            if (returnId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid return ID."
                });
            }

            var result =
                await _saleService.GetReturnByIdAsync(returnId);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Sale return not found."
                });
            }

            return Ok(result);
        }

        // =====================================================
        // SALE CANCELLATION
        // =====================================================

        // POST: api/Sales/5/cancel
        [HttpPost("{id}/cancel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Cancel(
            int id,
            CancelSaleRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return BadRequest(new
                {
                    message = "Cancellation reason is required."
                });
            }

            var existingSale = await _saleService.GetByIdAsync(id);

            if (existingSale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            try
            {
                var cancelled =
                    await _saleService.CancelAsync(id, request);

                if (!cancelled)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                return Ok(new
                {
                    message = "Sale cancelled successfully.",
                    saleId = id,
                    invoiceNumber = existingSale.InvoiceNumber
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Sale could not be cancelled because of a database conflict."
                });
            }
        }
    }
}
