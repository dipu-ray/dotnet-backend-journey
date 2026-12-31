
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerAdvanceController : ControllerBase
    {
        private readonly ICustomerAdvanceService _customerAdvanceService;

        public CustomerAdvanceController(
            ICustomerAdvanceService customerAdvanceService)
        {
            _customerAdvanceService = customerAdvanceService;
        }

        // GET: api/CustomerAdvance/{customerId}
        [HttpGet("{customerId:int}")]
        public async Task<IActionResult> GetWallet(int customerId)
        {
            if (customerId <= 0)
                return BadRequest("Invalid customer ID.");

            var wallet = await _customerAdvanceService
                .GetWalletAsync(customerId);

            if (wallet == null)
                return NotFound("Customer not found.");

            return Ok(wallet);
        }

        // GET: api/CustomerAdvance/{customerId}/balance

        [HttpGet("{customerId:int}/balance")]
        public async Task<IActionResult> GetAvailableBalance(int customerId)
        {
            if (customerId <= 0)
                return BadRequest("Invalid customer ID.");

            try
            {
                var balance = await _customerAdvanceService
                    .GetAvailableBalanceAsync(customerId);

                return Ok(new
                {
                    CustomerId = customerId,
                    AvailableBalance = balance
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Customer not found.");
            }
        }

    }
}
