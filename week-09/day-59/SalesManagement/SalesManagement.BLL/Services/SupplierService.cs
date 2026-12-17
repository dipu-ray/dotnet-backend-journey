
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _unitOfWork.Suppliers.GetAllAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Suppliers.GetByIdAsync(id);
        }

        public async Task AddAsync(Supplier supplier)
        {
            await _unitOfWork.Suppliers.AddAsync(supplier);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Supplier supplier)
        {
            var existingSupplier = await _unitOfWork.Suppliers.GetByIdAsync(supplier.Id);

            if (existingSupplier != null)
            {
                existingSupplier.Name = supplier.Name;
                existingSupplier.Phone = supplier.Phone;
                existingSupplier.Email = supplier.Email;
                existingSupplier.Address = supplier.Address;
                existingSupplier.OpeningBalance = supplier.OpeningBalance;

                await _unitOfWork.SaveAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);

            if (supplier != null)
            {
                _unitOfWork.Suppliers.Delete(supplier);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
