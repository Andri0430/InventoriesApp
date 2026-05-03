using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Enums;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class StockOutRepository : GenericRepository<StockOutEntity>, IStockOutRepository
    {
        public StockOutRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<StockOutEntity>> GetAllStockOutWithDetailAsync()
        {
            return await _dbSet
                .Include(s => s.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockOutEntity>> GetStockOutByProductCode(string productCode)
        {
            return await _dbSet
                .Include(s => s.Product)
                .Where(s => s.Product!.Code == productCode)
                .ToListAsync();
        }

        public async Task<(IEnumerable<StockOutEntity> Data, int TotalData)> GetPagedStockOutAsync(QueryParameters parameters)
        {
            var query = _dbSet
                .Include(s => s.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim();
                var hasStatusFilter = Enum.TryParse<StockStatus>(search, true, out var parsedStatus);

                query = query.Where(s =>
                    (s.Product != null && (s.Product.Name.Contains(search) || s.Product.Code.Contains(search))) ||
                    s.Reason.Contains(search) ||
                    (hasStatusFilter && s.Status == parsedStatus));
            }

            var isAscending = !string.Equals(parameters.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            query = parameters.SortBy?.ToLower() switch
            {
                "product" => isAscending ? query.OrderBy(s => s.Product!.Name) : query.OrderByDescending(s => s.Product!.Name),
                "quantity" => isAscending ? query.OrderBy(s => s.Quantity) : query.OrderByDescending(s => s.Quantity),
                "status" => isAscending ? query.OrderBy(s => s.Status) : query.OrderByDescending(s => s.Status),
                "reason" => isAscending ? query.OrderBy(s => s.Reason) : query.OrderByDescending(s => s.Reason),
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
