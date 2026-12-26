using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public CustomerService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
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
            customer.Name = customer.Name.Trim();
            customer.Phone = customer.Phone.Trim();
            customer.Email = customer.Email?.Trim();
            customer.Address = customer.Address?.Trim();

            await _unitOfWork.Customers.AddAsync(customer);

            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existingCustomer =
                await _unitOfWork.Customers.GetByIdAsync(customer.Id);

            if (existingCustomer == null)
                return;

            // Check existing financial history
            bool hasFinancialHistory =
                await _context.Sales
                    .AnyAsync(s => s.CustomerId == customer.Id)
                ||
                await _context.CustomerCreditTransactions
                    .AnyAsync(t => t.CustomerId == customer.Id);

            // Prevent OpeningBalance modification
            // after financial history has been created
            if (hasFinancialHistory &&
                existingCustomer.OpeningBalance != customer.OpeningBalance)
            {
                throw new InvalidOperationException(
                    "Opening balance cannot be changed because this customer already has financial transactions."
                );
            }

            // Update customer information
            existingCustomer.Name = customer.Name.Trim();
            existingCustomer.Phone = customer.Phone.Trim();
            existingCustomer.Email = customer.Email?.Trim();
            existingCustomer.Address = customer.Address?.Trim();

            // Update OpeningBalance only when allowed
            if (!hasFinancialHistory)
            {
                existingCustomer.OpeningBalance =
                    customer.OpeningBalance;
            }

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer =
                await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer != null)
            {
                _unitOfWork.Customers.Delete(customer);

                await _unitOfWork.SaveAsync();
            }
        }
    }
}