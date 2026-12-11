
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _unitOfWork.Customers.GetAllAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Customers.GetByIdAsync(id);
        }

        public async Task AddAsync(Customer customer)
        {
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(customer.Id);

            if (existingCustomer != null)
            {
                existingCustomer.Name = customer.Name;
                existingCustomer.Phone = customer.Phone;
                existingCustomer.Email = customer.Email;
                existingCustomer.Address = customer.Address;
                existingCustomer.OpeningBalance = customer.OpeningBalance;

                await _unitOfWork.SaveAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer != null)
            {
                _unitOfWork.Customers.Delete(customer);
                await _unitOfWork.SaveAsync();
            }
        }

        // Get Customer Credit Balance
        public async Task<decimal> GetCreditBalanceAsync(int customerId)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);

            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            return await _unitOfWork.CustomerCreditTransactions
                .GetTotalCreditByCustomerIdAsync(customerId);
        }
    }
}
