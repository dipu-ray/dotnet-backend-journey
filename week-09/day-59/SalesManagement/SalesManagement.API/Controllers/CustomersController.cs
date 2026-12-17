
using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        // GET CUSTOMER CREDIT BALANCE
        [HttpGet("{id}/credit-balance")]
        public async Task<IActionResult> GetCreditBalance(int id)
        {
            try
            {
                var balance = await _customerService.GetCreditBalanceAsync(id);

                return Ok(new
                {
                    customerId = id,
                    creditBalance = balance
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "Customer not found.")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _customerService.AddAsync(customer);
            return Ok(customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer customer)
        {
            if (id != customer.Id)
                return BadRequest();

            var existingCustomer = await _customerService.GetByIdAsync(id);

            if (existingCustomer == null)
                return NotFound();

            await _customerService.UpdateAsync(customer);
            return Ok(customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            await _customerService.DeleteAsync(id);
            return Ok("Customer deleted successfully.");
        }
    }
}
