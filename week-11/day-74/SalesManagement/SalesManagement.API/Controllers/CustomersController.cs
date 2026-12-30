
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // =====================================
        // GET: api/Customers
        // =====================================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        // =====================================
        // GET: api/Customers/{id}
        // =====================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid customer ID.");

            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                return NotFound("Customer not found.");

            return Ok(customer);
        }

        // =====================================
        // GET: api/Customers/{id}/ledger
        // =====================================

        [HttpGet("{id}/ledger")]
        public async Task<IActionResult> GetLedger(
            int id,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            if (id <= 0)
                return BadRequest("Invalid customer ID.");

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(
                    "From date cannot be greater than To date."
                );
            }

            try
            {
                var ledger = await _customerService.GetLedgerAsync(
                    id,
                    fromDate,
                    toDate
                );

                if (ledger == null)
                    return NotFound("Customer not found.");

                return Ok(ledger);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // =====================================
        // POST: api/Customers
        // =====================================

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _customerService.AddAsync(customer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                customer
            );
        }

        // =====================================
        // PUT: api/Customers/{id}
        // =====================================

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer customer)
        {
            if (id <= 0)
                return BadRequest("Invalid customer ID.");

            if (id != customer.Id)
                return BadRequest("Route ID and Customer ID do not match.");

            var existingCustomer = await _customerService.GetByIdAsync(id);

            if (existingCustomer == null)
                return NotFound("Customer not found.");

            try
            {
                await _customerService.UpdateAsync(customer);
                return Ok(customer);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Customer update failed due to related database constraints."
                );
            }
        }

        // =====================================
        // DELETE: api/Customers/{id}
        // =====================================

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid customer ID.");

            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                return NotFound("Customer not found.");

            try
            {
                await _customerService.DeleteAsync(id);

                return Ok("Customer deleted successfully.");
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Cannot delete this customer because related records exist."
                );
            }
        }
    }
}
