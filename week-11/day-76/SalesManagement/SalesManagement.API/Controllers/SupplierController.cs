
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.BLL.Services;
using SalesManagement.Model.DTOs;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // GET: api/Supplier
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _supplierService.GetAllAsync();

            return Ok(suppliers);
        }

        // GET: api/Supplier/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid supplier ID.");

            var supplier = await _supplierService.GetByIdAsync(id);

            if (supplier == null)
                return NotFound("Supplier not found.");

            return Ok(supplier);
        }

        // GET: api/Supplier/5/ledger
        [HttpGet("{supplierId}/ledger")]
        public async Task<IActionResult> GetLedger(
            int supplierId,
            [FromQuery] DateOnly? fromDate = null,
            [FromQuery] DateOnly? toDate = null)
        {
            if (supplierId <= 0)
                return BadRequest("Invalid supplier ID.");

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                return BadRequest(
                    "From date cannot be greater than To date.");
            }

            try
            {
                var ledger = await _supplierService.GetLedgerAsync(
                    supplierId,
                    fromDate,
                    toDate);

                if (ledger == null)
                    return NotFound("Supplier not found.");

                return Ok(ledger);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // =====================================
        // POST: api/Supplier/ledger-adjustment
        // Create Manual Debit / Credit
        // =====================================

        [HttpPost("ledger-adjustment")]
        public async Task<IActionResult> CreateLedgerAdjustment(
            [FromBody] CreateSupplierLedgerAdjustmentDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Generate one UTC timestamp and reuse it.
                request.TransactionDate ??= DateTimeOffset.UtcNow;

                var created =
                    await _supplierService.CreateLedgerAdjustmentAsync(request);

                if (!created)
                    return NotFound("Supplier not found.");

                string transactionType =
                    request.TransactionType == 1
                        ? "Debit"
                        : "Credit";

                return Ok(new
                {
                    message = $"Supplier ledger {transactionType} adjustment created successfully.",
                    supplierId = request.SupplierId,
                    transactionType,
                    amount = request.Amount,
                    referenceNumber = request.ReferenceNumber,
                    transactionDate = request.TransactionDate.Value.UtcDateTime
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException)
            {
                return BadRequest(
                    "Unable to create supplier ledger adjustment.");
            }
        }

        // POST: api/Supplier
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplierRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Supplier name is required.");

            if (string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Supplier phone is required.");

            try
            {
                var supplier = await _supplierService.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = supplier.Id },
                    supplier);
            }
            catch (DbUpdateException)
            {
                return BadRequest("Unable to create supplier.");
            }
        }

        // PUT: api/Supplier/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplierRequestDto request)
        {
            if (id <= 0)
                return BadRequest("Invalid supplier ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Supplier name is required.");

            if (string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Supplier phone is required.");

            try
            {
                var updated = await _supplierService.UpdateAsync(id, request);

                if (!updated)
                    return NotFound("Supplier not found.");

                return Ok("Supplier updated successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DbUpdateException)
            {
                return BadRequest("Unable to update supplier.");
            }
        }

        // DELETE: api/Supplier/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid supplier ID.");

            try
            {
                var deleted = await _supplierService.DeleteAsync(id);

                if (!deleted)
                    return NotFound("Supplier not found.");

                return Ok("Supplier deleted successfully.");
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Supplier cannot be deleted because related records exist.");
            }
        }
    }
}
