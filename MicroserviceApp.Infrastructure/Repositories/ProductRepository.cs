using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<ProductEntity>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }
        public async Task<IEnumerable<ProductEntity>> GetProductListWithDetailAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<ProductEntity?> GetProductByCodeAsync(string code)
        {
            return await _dbSet
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Code == code);
        }

        public async Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsAsync(QueryParameters parameters)
        {
            var query = _dbSet.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                query = query.Where(p => p.Name.Contains(parameters.Search) || p.Code.Contains(parameters.Search));
            }

            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var isAscending = parameters.SortDirection.ToLower() == "asc";

                query = parameters.SortBy.ToLower() switch
                {
                    "name" => isAscending ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                    "price" => isAscending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                    "stock" => isAscending ? query.OrderBy(p => p.Stock) : query.OrderByDescending(p => p.Stock),
                    _ => query.OrderBy(p => p.Id) // Default
                };
            }
            else
            {
                query = query.OrderBy(p => p.Id); // Default
            }

            var totalData = query.Count();

            var data = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (data, totalData);
        }

        public async Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsDeActived(int page, int pageSize)
        {
            var query = _dbSet.Where(p => !p.IsActive).Include(p => p.Category).AsQueryable();
            var totalData = await query.CountAsync();

            var data = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

            return (data, totalData);
        }

        public async Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsActived(int page, int pageSize)
        {
            var query = _dbSet.Where(p => p.IsActive).Include(p => p.Category).AsQueryable();
            var totalData = await query.CountAsync();

            var data = await query
               .OrderBy(p => p.Name)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();

            return (data, totalData);
        }

        public async Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPageProductStockLow(int page, int pageSize)
        {
            var query = _dbSet.Where(p => p.IsStockLow()).Include(p => p.Category).AsQueryable();
            var totalData = await query.CountAsync();

            var data = await query
               .OrderBy(p => p.Name)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();

            return (data, totalData);
        }

        public async Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPageProductStockOut(int page, int pageSize)
        {
            var query = _dbSet.Where(p => p.IsOutOfStock()).Include(p => p.Category).AsQueryable();
            var totalData = await query.CountAsync();

            var data = await query
               .OrderBy(p => p.Name)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();

            return (data, totalData);
        }
    }
}