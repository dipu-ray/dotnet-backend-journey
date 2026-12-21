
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

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.SaveAsync();

            return true;
        }
    }
}
