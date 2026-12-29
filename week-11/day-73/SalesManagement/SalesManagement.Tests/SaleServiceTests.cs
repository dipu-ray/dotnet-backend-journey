
using Moq;
using Xunit;
using SalesManagement.BLL.Services;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.Tests
{
    public class SaleServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ISaleRepository> _saleRepositoryMock;
        private readonly SaleService _saleService;

        public SaleServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _saleRepositoryMock = new Mock<ISaleRepository>();

            _unitOfWorkMock
                .Setup(x => x.Sales)
                .Returns(_saleRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.SaveAsync())
                .Returns(Task.CompletedTask);

            // UpdateAsync does not use ApplicationDbContext.
            _saleService = new SaleService(
                _unitOfWorkMock.Object,
                null!
            );
        }

        private Sale CreateSale()
        {
            return new Sale
            {
                Id = 1,
                InvoiceNumber = "INV-001",
                CustomerId = 1,
                SaleDate = new DateTime(2026, 12, 24),
                TotalAmount = 1000,
                Discount = 100,
                NetAmount = 900,
                Notes = "Old Notes",
                Status = 1
            };
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateNotes_WhenSaleIsActive()
        {
            // Arrange
            var existingSale = CreateSale();

            var updatedSale = CreateSale();
            updatedSale.Notes = "Updated Notes";

            _saleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(existingSale);

            // Act
            await _saleService.UpdateAsync(updatedSale);

            // Assert
            Assert.Equal("Updated Notes", existingSale.Notes);

            _unitOfWorkMock.Verify(
                x => x.SaveAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldTrimNotes()
        {
            // Arrange
            var existingSale = CreateSale();

            var updatedSale = CreateSale();
            updatedSale.Notes = "  Updated Notes  ";

            _saleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(existingSale);

            // Act
            await _saleService.UpdateAsync(updatedSale);

            // Assert
            Assert.Equal("Updated Notes", existingSale.Notes);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenSaleIsCancelled()
        {
            // Arrange
            var existingSale = CreateSale();
            existingSale.Status = 2;

            var updatedSale = CreateSale();

            _saleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(existingSale);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _saleService.UpdateAsync(updatedSale)
            );

            Assert.Equal(
                "Only active sales can be updated.",
                exception.Message
            );

            _unitOfWorkMock.Verify(
                x => x.SaveAsync(),
                Times.Never
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenFinancialDataChanges()
        {
            // Arrange
            var existingSale = CreateSale();

            var updatedSale = CreateSale();
            updatedSale.Discount = 200;

            _saleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(existingSale);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _saleService.UpdateAsync(updatedSale)
            );

            Assert.Contains(
                "financial details",
                exception.Message
            );

            _unitOfWorkMock.Verify(
                x => x.SaveAsync(),
                Times.Never
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenSaleDoesNotExist()
        {
            // Arrange
            var updatedSale = CreateSale();

            _saleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Sale?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _saleService.UpdateAsync(updatedSale)
            );

            Assert.Equal("Sale not found.", exception.Message);
        }
    }
}
