
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.DTOs;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchaseController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        // GET: api/Purchase
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var purchases = await _purchaseService.GetAllAsync();
            return Ok(purchases);
        }

        // GET: api/Purchase/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid purchase ID." });

            var purchase = await _purchaseService.GetByIdAsync(id);

            if (purchase == null)
                return NotFound(new { message = "Purchase not found." });

            return Ok(purchase);
        }

        // POST: api/Purchase
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePurchaseRequestDto request)
        {
            try
            {
                var purchase = await _purchaseService.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = purchase.Id },
                    purchase);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Purchase/1/payment
        [HttpPost("{purchaseId}/payment")]
        public async Task<IActionResult> AddPayment(
            int purchaseId,
            [FromBody] CreatePurchasePaymentRequestDto request)
        {
            try
            {
                if (purchaseId <= 0)
                    return BadRequest(new { message = "Invalid purchase ID." });

                var result = await _purchaseService.AddPaymentAsync(
                    purchaseId,
                    request);

                if (!result)
                    return NotFound(new { message = "Purchase not found." });

                var purchase = await _purchaseService.GetByIdAsync(purchaseId);

                return Ok(new
                {
                    message = "Purchase payment added successfully.",
                    purchase
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Purchase/1/cancel
        [HttpPost("{purchaseId}/cancel")]
        public async Task<IActionResult> Cancel(
            int purchaseId,
            [FromBody] CancelPurchaseRequestDto request)
        {
            try
            {
                if (purchaseId <= 0)
                    return BadRequest(new { message = "Invalid purchase ID." });

                var result = await _purchaseService.CancelAsync(
                    purchaseId,
                    request);

                if (!result)
                    return NotFound(new { message = "Purchase not found." });

                var purchase = await _purchaseService.GetByIdAsync(purchaseId);

                return Ok(new
                {
                    message = "Purchase cancelled successfully.",
                    purchase
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Purchase/1/returns
        [HttpGet("{purchaseId}/returns")]
        public async Task<IActionResult> GetReturnsByPurchaseId(int purchaseId)
        {
            try
            {
                if (purchaseId <= 0)
                    return BadRequest(new { message = "Invalid purchase ID." });

                var returns = await _purchaseService
                    .GetReturnsByPurchaseIdAsync(purchaseId);

                return Ok(returns);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Purchase/return
        [HttpPost("return")]
        public async Task<IActionResult> CreateReturn(
            [FromBody] CreatePurchaseReturnRequestDto request)
        {
            try
            {
                var purchaseReturn = await _purchaseService
                    .CreateReturnAsync(request);

                return Ok(new
                {
                    message = "Purchase return created successfully.",
                    purchaseReturn
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
