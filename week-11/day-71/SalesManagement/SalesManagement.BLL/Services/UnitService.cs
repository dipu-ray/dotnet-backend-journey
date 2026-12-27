
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UnitService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Units
        public async Task<IEnumerable<Unit>> GetAllAsync()
        {
            return await _unitOfWork.Units.GetAllAsync();
        }

        // Get Unit By ID
        public async Task<Unit?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Units.GetByIdAsync(id);
        }

        // Create Unit
        public async Task<Unit> CreateAsync(Unit unit)
        {
            unit.Id = 0;
            unit.Name = unit.Name.Trim();
            unit.ShortName = unit.ShortName.Trim();

            var units = await _unitOfWork.Units.GetAllAsync();

            bool nameExists = units.Any(u =>
                u.Name.Equals(
                    unit.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (nameExists)
                throw new InvalidOperationException(
                    "A unit with this name already exists.");

            bool shortNameExists = units.Any(u =>
                u.ShortName.Equals(
                    unit.ShortName,
                    StringComparison.OrdinalIgnoreCase));

            if (shortNameExists)
                throw new InvalidOperationException(
                    "A unit with this short name already exists.");

            await _unitOfWork.Units.AddAsync(unit);
            await _unitOfWork.SaveAsync();

            return unit;
        }

        // Update Unit
        public async Task<bool> UpdateAsync(int id, Unit unit)
        {
            var existingUnit =
                await _unitOfWork.Units.GetByIdAsync(id);

            if (existingUnit == null)
                return false;

            unit.Name = unit.Name.Trim();
            unit.ShortName = unit.ShortName.Trim();

            var units = await _unitOfWork.Units.GetAllAsync();

            bool nameExists = units.Any(u =>
                u.Id != id &&
                u.Name.Equals(
                    unit.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (nameExists)
                throw new InvalidOperationException(
                    "A unit with this name already exists.");

            bool shortNameExists = units.Any(u =>
                u.Id != id &&
                u.ShortName.Equals(
                    unit.ShortName,
                    StringComparison.OrdinalIgnoreCase));

            if (shortNameExists)
                throw new InvalidOperationException(
                    "A unit with this short name already exists.");

            existingUnit.Name = unit.Name;
            existingUnit.ShortName = unit.ShortName;
            existingUnit.IsActive = unit.IsActive;

            _unitOfWork.Units.Update(existingUnit);

            await _unitOfWork.SaveAsync();

            return true;
        }

        // Delete Unit
        public async Task<bool> DeleteAsync(int id)
        {
            var unit =
                await _unitOfWork.Units.GetByIdAsync(id);

            if (unit == null)
                return false;

            bool hasProducts =
                await _unitOfWork.Products.HasProductsByUnitAsync(id);

            if (hasProducts)
                throw new InvalidOperationException(
                    "Cannot delete this unit because products are assigned to it.");

            _unitOfWork.Units.Delete(unit);

            await _unitOfWork.SaveAsync();

            return true;
        }
    }
}
