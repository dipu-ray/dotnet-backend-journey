
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Categories
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _unitOfWork.Categories.GetAllAsync();
        }

        // Get Category By ID
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Categories.GetByIdAsync(id);
        }

        // Create Category
        public async Task<Category> CreateAsync(Category category)
        {
            category.Id = 0;
            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            var categories = await _unitOfWork.Categories.GetAllAsync();

            bool nameExists = categories.Any(c =>
                c.Name.Equals(
                    category.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (nameExists)
                throw new InvalidOperationException(
                    "A category with this name already exists.");

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveAsync();

            return category;
        }

        // Update Category
        public async Task<bool> UpdateAsync(int id, Category category)
        {
            var existingCategory =
                await _unitOfWork.Categories.GetByIdAsync(id);

            if (existingCategory == null)
                return false;

            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            var categories = await _unitOfWork.Categories.GetAllAsync();

            bool nameExists = categories.Any(c =>
                c.Id != id &&
                c.Name.Equals(
                    category.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (nameExists)
                throw new InvalidOperationException(
                    "A category with this name already exists.");

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.IsActive = category.IsActive;

            _unitOfWork.Categories.Update(existingCategory);

            await _unitOfWork.SaveAsync();

            return true;
        }

        // Delete Category
        public async Task<bool> DeleteAsync(int id)
        {
            var category =
                await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return false;

            bool hasProducts =
                await _unitOfWork.Products.HasProductsByCategoryAsync(id);

            if (hasProducts)
                throw new InvalidOperationException(
                    "Cannot delete this category because products are assigned to it.");

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.SaveAsync();

            return true;
        }
    }
}
