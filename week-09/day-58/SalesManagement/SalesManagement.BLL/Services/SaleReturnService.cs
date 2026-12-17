
using Microsoft.EntityFrameworkCore;
using System.Data;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Enums;

namespace SalesManagement.BLL.Services
{
    public class SaleReturnService : ISaleReturnService
    {
        private readonly ApplicationDbContext _context;

        public SaleReturnService(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE SALE RETURN
        public async Task<SaleReturnResponseDto> CreateReturnAsync(
            SaleReturnRequestDto request)
        {
            if (request == null)
                throw new Exception("Invalid return request.");

            if (request.SaleId <= 0)
                throw new Exception("Invalid Sale ID.");

            if (string.IsNullOrWhiteSpace(request.ReturnReason))
                throw new Exception("Return reason is required.");

            if (request.Items == null || request.Items.Count == 0)
                throw new Exception("At least one return item is required.");

            if (!Enum.IsDefined(typeof(ReturnPaymentMethod), request.PaymentMethod))
                throw new Exception("Invalid return payment method.");

            if (request.Items.Any(x =>
                !Enum.IsDefined(typeof(ReturnCondition), x.Condition)))
                throw new Exception("Invalid return condition.");

            if (request.Items.Any(x => x.Quantity <= 0))
                throw new Exception("Return quantity must be greater than zero.");

            if (request.Items
                .GroupBy(x => x.SaleDetailId)
                .Any(g => g.Count() > 1))
                throw new Exception("Duplicate sale detail items are not allowed.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // FIND ORIGINAL SALE
                var sale = await _context.Sales
                    .FirstOrDefaultAsync(s => s.Id == request.SaleId);

                if (sale == null)
                    throw new Exception("Sale not found.");

                if (sale.Status == SaleStatus.Cancelled)
                    throw new Exception("Cancelled sale cannot be returned.");

                if (sale.Status == SaleStatus.Returned)
                    throw new Exception("This sale has already been fully returned.");

                if (sale.Status != SaleStatus.Completed &&
                    sale.Status != SaleStatus.PartiallyReturned)
                    throw new Exception("This sale cannot be returned.");

                if (sale.TotalAmount <= 0)
                    throw new Exception("Invalid original sale amount.");

                // GET ORIGINAL SALE DETAILS
                var saleDetails = await _context.SaleDetails
                    .Where(sd => sd.SaleId == sale.Id)
                    .ToListAsync();

                if (saleDetails.Count == 0)
                    throw new Exception("No sale details found.");

                var saleDetailsDictionary = saleDetails
                    .ToDictionary(sd => sd.Id);

                // VALIDATE SALE DETAIL IDS
                foreach (var item in request.Items)
                {
                    if (!saleDetailsDictionary.ContainsKey(item.SaleDetailId))
                    {
                        throw new Exception(
                            $"Sale detail ID {item.SaleDetailId} does not belong to this sale.");
                    }
                }

                // GET PREVIOUS RETURN DETAILS
                var previousReturns = await (
                    from rd in _context.SaleReturnDetails
                    join sr in _context.SaleReturns
                        on rd.SaleReturnId equals sr.Id
                    where sr.SaleId == sale.Id
                    select new
                    {
                        rd.SaleDetailId,
                        rd.Quantity,
                        rd.UnitPrice
                    }
                ).ToListAsync();

                var previousReturnedQuantities = previousReturns
                    .GroupBy(x => x.SaleDetailId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.Quantity));

                // VALIDATE RETURNABLE QUANTITY
                foreach (var item in request.Items)
                {
                    var originalDetail =
                        saleDetailsDictionary[item.SaleDetailId];

                    previousReturnedQuantities.TryGetValue(
                        item.SaleDetailId,
                        out decimal previousQuantity);

                    decimal remainingQuantity =
                        originalDetail.Quantity - previousQuantity;

                    if (item.Quantity > remainingQuantity)
                    {
                        throw new Exception(
                            $"Cannot return {item.Quantity}. " +
                            $"Remaining returnable quantity: {remainingQuantity}.");
                    }
                }

                // GET PRODUCTS
                var productIds = request.Items
                    .Select(x => saleDetailsDictionary[x.SaleDetailId].ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var productId in productIds)
                {
                    if (!products.ContainsKey(productId))
                    {
                        throw new Exception(
                            $"Product ID {productId} not found.");
                    }
                }

                // CALCULATE PREVIOUS RETURNED GROSS AMOUNT
                decimal previousReturnedGross = previousReturns.Sum(
                    x => x.Quantity * x.UnitPrice);

                // CALCULATE CURRENT RETURN GROSS AMOUNT
                var returnItems = request.Items.Select(item =>
                {
                    var originalDetail =
                        saleDetailsDictionary[item.SaleDetailId];

                    return new
                    {
                        RequestItem = item,
                        OriginalDetail = originalDetail,
                        GrossAmount =
                            item.Quantity * originalDetail.UnitPrice
                    };
                }).ToList();

                decimal currentReturnGross = returnItems.Sum(
                    x => x.GrossAmount);

                decimal cumulativeReturnedGross =
                    previousReturnedGross + currentReturnGross;

                if (cumulativeReturnedGross > sale.TotalAmount)
                    throw new Exception("Invalid cumulative return amount.");

                // PROPORTIONAL DISCOUNT ALLOCATION
                decimal previousAllocatedDiscount =
                    previousReturnedGross >= sale.TotalAmount
                        ? sale.Discount
                        : Math.Round(
                            sale.Discount * previousReturnedGross /
                            sale.TotalAmount,
                            2,
                            MidpointRounding.AwayFromZero);

                decimal cumulativeAllocatedDiscount =
                    cumulativeReturnedGross >= sale.TotalAmount
                        ? sale.Discount
                        : Math.Round(
                            sale.Discount * cumulativeReturnedGross /
                            sale.TotalAmount,
                            2,
                            MidpointRounding.AwayFromZero);

                decimal currentReturnDiscount =
                    cumulativeAllocatedDiscount -
                    previousAllocatedDiscount;

                // CREATE SALE RETURN RECORD
                var saleReturn = new SaleReturn
                {
                    SaleId = sale.Id,
                    ReturnDate = DateTime.Now,
                    PaymentMethod = request.PaymentMethod,
                    ReturnReason = request.ReturnReason.Trim(),
                    Notes = request.Notes
                };

                await _context.SaleReturns.AddAsync(saleReturn);
                await _context.SaveChangesAsync();

                // CREATE RETURN DETAILS
                decimal remainingDiscount = currentReturnDiscount;
                decimal totalReturnAmount = 0;

                for (int i = 0; i < returnItems.Count; i++)
                {
                    var item = returnItems[i];

                    decimal allocatedDiscount;

                    if (i == returnItems.Count - 1)
                    {
                        // LAST ITEM GETS REMAINING DISCOUNT
                        allocatedDiscount = remainingDiscount;
                    }
                    else if (currentReturnGross > 0)
                    {
                        // ROUND DOWN TO AVOID OVER-ALLOCATION
                        allocatedDiscount = Math.Floor(
                            currentReturnDiscount *
                            item.GrossAmount /
                            currentReturnGross * 100) / 100;
                    }
                    else
                    {
                        allocatedDiscount = 0;
                    }

                    remainingDiscount -= allocatedDiscount;

                    decimal itemRefundAmount =
                        item.GrossAmount - allocatedDiscount;

                    totalReturnAmount += itemRefundAmount;

                    var returnDetail = new SaleReturnDetails
                    {
                        SaleReturnId = saleReturn.Id,
                        SaleDetailId = item.OriginalDetail.Id,
                        ProductId = item.OriginalDetail.ProductId,
                        Quantity = item.RequestItem.Quantity,
                        UnitPrice = item.OriginalDetail.UnitPrice,
                        TotalPrice = itemRefundAmount,
                        Condition = item.RequestItem.Condition
                    };

                    await _context.SaleReturnDetails.AddAsync(returnDetail);

                    // RESTORE STOCK ONLY FOR GOOD PRODUCTS
                    if (item.RequestItem.Condition == ReturnCondition.Good)
                    {
                        products[item.OriginalDetail.ProductId]
                            .StockQuantity += item.RequestItem.Quantity;
                    }
                }

                saleReturn.TotalReturnAmount = totalReturnAmount;

                // CUSTOMER CREDIT TRANSACTION
                if (request.PaymentMethod == ReturnPaymentMethod.CustomerCredit &&
                    totalReturnAmount > 0)
                {
                    var creditTransaction = new CustomerCreditTransaction
                    {
                        CustomerId = sale.CustomerId,
                        SaleReturnId = saleReturn.Id,
                        Amount = totalReturnAmount,
                        TransactionDate = DateTime.Now,
                        Description =
                            $"Customer credit from sale return #{saleReturn.Id}"
                    };

                    await _context.CustomerCreditTransactions.AddAsync(
                        creditTransaction);
                }

                // UPDATE SALE STATUS
                var updatedReturnedQuantities =
                    new Dictionary<int, decimal>(previousReturnedQuantities);

                foreach (var item in request.Items)
                {
                    updatedReturnedQuantities.TryGetValue(
                        item.SaleDetailId,
                        out decimal previousQuantity);

                    updatedReturnedQuantities[item.SaleDetailId] =
                        previousQuantity + item.Quantity;
                }

                bool fullyReturned = saleDetails.All(detail =>
                    updatedReturnedQuantities.TryGetValue(
                        detail.Id,
                        out decimal returnedQuantity) &&
                    returnedQuantity >= detail.Quantity);

                sale.Status = fullyReturned
                    ? SaleStatus.Returned
                    : SaleStatus.PartiallyReturned;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (await GetReturnByIdAsync(saleReturn.Id))!;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // GET ALL RETURNS OF A SALE
        public async Task<IEnumerable<SaleReturnResponseDto>>
            GetReturnsBySaleIdAsync(int saleId)
        {
            var returnIds = await _context.SaleReturns
                .AsNoTracking()
                .Where(x => x.SaleId == saleId)
                .OrderByDescending(x => x.ReturnDate)
                .Select(x => x.Id)
                .ToListAsync();

            var results = new List<SaleReturnResponseDto>();

            foreach (var id in returnIds)
            {
                var result = await GetReturnByIdAsync(id);

                if (result != null)
                    results.Add(result);
            }

            return results;
        }

        // GET RETURN DETAILS BY ID
        public async Task<SaleReturnResponseDto?> GetReturnByIdAsync(int id)
        {
            var saleReturn = await (
                from sr in _context.SaleReturns.AsNoTracking()
                join sale in _context.Sales.AsNoTracking()
                    on sr.SaleId equals sale.Id
                join customer in _context.Customers.AsNoTracking()
                    on sale.CustomerId equals customer.Id
                where sr.Id == id
                select new SaleReturnResponseDto
                {
                    Id = sr.Id,
                    SaleId = sr.SaleId,
                    InvoiceNumber = sale.InvoiceNumber,
                    CustomerName = customer.Name,
                    ReturnDate = sr.ReturnDate,
                    TotalReturnAmount = sr.TotalReturnAmount,
                    PaymentMethod = sr.PaymentMethod,
                    ReturnReason = sr.ReturnReason,
                    Notes = sr.Notes
                }
            ).FirstOrDefaultAsync();

            if (saleReturn == null)
                return null;

            saleReturn.Items = await (
                from rd in _context.SaleReturnDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on rd.ProductId equals product.Id
                where rd.SaleReturnId == id
                select new SaleReturnItemResponseDto
                {
                    Id = rd.Id,
                    SaleDetailId = rd.SaleDetailId,
                    ProductId = rd.ProductId,
                    ProductName = product.Name,
                    Quantity = rd.Quantity,
                    UnitPrice = rd.UnitPrice,

                    // DISCOUNT = GROSS AMOUNT - NET REFUND
                    AllocatedDiscount =
                        (rd.Quantity * rd.UnitPrice) - rd.TotalPrice,

                    TotalPrice = rd.TotalPrice,
                    Condition = rd.Condition
                }
            ).ToListAsync();

            return saleReturn;
        }
    }
}
