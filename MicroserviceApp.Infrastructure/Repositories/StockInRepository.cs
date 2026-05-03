using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Enums;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class StockInRepository : GenericRepository<StockInEntity>, IStockInRepository
    {
        public StockInRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<StockInEntity>> GetAllStockInWithDetailsAsync()
        {
            return await _dbSet
                .Include(s => s.Product)
                .Include(s => s.Supplier)
                .ToListAsync();
        }

        public async Task<(IEnumerable<StockInEntity> Data, int TotalData)> GetPagedStockInAsync(QueryParameters parameters)
        {
            var query = _dbSet
                .Include(s => s.Product)
                .Include(s => s.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim();
                var hasStatusFilter = Enum.TryParse<StockStatus>(search, true, out var parsedStatus);

                query = query.Where(s =>
                    (s.Product != null && (s.Product.Name.Contains(search) || s.Product.Code.Contains(search))) ||
                    (s.Supplier != null && (s.Supplier.Name.Contains(search) || s.Supplier.Email.Contains(search))) ||
                    (hasStatusFilter && s.Status == parsedStatus));
            }

            var isAscending = !string.Equals(parameters.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            query = parameters.SortBy?.ToLower() switch
            {
                "product" => isAscending ? query.OrderBy(s => s.Product!.Name) : query.OrderByDescending(s => s.Product!.Name),
                "supplier" => isAscending ? query.OrderBy(s => s.Supplier!.Name) : query.OrderByDescending(s => s.Supplier!.Name),
                "quantity" => isAscending ? query.OrderBy(s => s.Quantity) : query.OrderByDescending(s => s.Quantity),
                "status" => isAscending ? query.OrderBy(s => s.Status) : query.OrderByDescending(s => s.Status),
                "approved" => isAscending ? query.OrderBy(s => s.DateApproved) : query.OrderByDescending(s => s.DateApproved),
                "canceled" => isAscending ? query.OrderBy(s => s.DateCanceled) : query.OrderByDescending(s => s.DateCanceled),
                _ => isAscending ? query.OrderBy(s => s.DateDraft) : query.OrderByDescending(s => s.DateDraft)
            };

            var totalData = await query.CountAsync();
            var data = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (data, totalData);
        }
    }
}
