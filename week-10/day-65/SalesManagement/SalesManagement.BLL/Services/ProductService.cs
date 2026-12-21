
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Products with Category and Unit
        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products =
                await _unitOfWork.Products.GetAllWithDetailsAsync();

            return products.Select(MapToDto);
        }

        // Get Product By ID with Category and Unit
        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product =
                await _unitOfWork.Products.GetByIdWithDetailsAsync(id);

            if (product == null)
                return null;

            return MapToDto(product);
        }

        // Create Product
        public async Task AddAsync(Product product)
        {
            var category =
                await _unitOfWork.Categories.GetByIdAsync(product.CategoryId);

            if (category == null)
                throw new ArgumentException("Invalid Category ID.");

            var unit =
                await _unitOfWork.Units.GetByIdAsync(product.UnitId);

            if (unit == null)
                throw new ArgumentException("Invalid Unit ID.");

            product.Id = 0;

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveAsync();
        }

        // Update Product
        public async Task UpdateAsync(Product product)
        {
            var existingProduct =
                await _unitOfWork.Products.GetByIdAsync(product.Id);

            if (existingProduct == null)
                throw new KeyNotFoundException("Product not found.");

            var category =
                await _unitOfWork.Categories.GetByIdAsync(product.CategoryId);

            if (category == null)
                throw new ArgumentException("Invalid Category ID.");

            var unit =
                await _unitOfWork.Units.GetByIdAsync(product.UnitId);

            if (unit == null)
                throw new ArgumentException("Invalid Unit ID.");

            existingProduct.Name = product.Name;
            existingProduct.ProductCode = product.ProductCode;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.UnitId = product.UnitId;
            existingProduct.PurchasePrice = product.PurchasePrice;
            existingProduct.SellingPrice = product.SellingPrice;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.Description = product.Description;
            existingProduct.IsActive = product.IsActive;

            await _unitOfWork.SaveAsync();
        }

        // Delete Product
        public async Task DeleteAsync(int id)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.SaveAsync();
        }

        // Map Product Entity to ProductResponseDto
        private static ProductResponseDto MapToDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                ProductCode = product.ProductCode,

                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,

                UnitId = product.UnitId,
                UnitName = product.Unit?.Name ?? string.Empty,
                UnitShortName = product.Unit?.ShortName ?? string.Empty,

                PurchasePrice = product.PurchasePrice,
                SellingPrice = product.SellingPrice,
                StockQuantity = product.StockQuantity,

                Description = product.Description,
                IsActive = product.IsActive
            };
        }
    }
}
