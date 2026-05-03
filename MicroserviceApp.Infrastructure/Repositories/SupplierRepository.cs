using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class SupplierRepository : GenericRepository<SupplierEntity>, ISupplierRepository
    {
        public SupplierRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<SupplierEntity> Data, int TotalData)> GetPagedSuppliersAsync(QueryParameters parameters)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                query = query.Where(c => c.Name.Contains(parameters.Search) || c.Email.Contains(parameters.Search) || c.Phone.Contains(parameters.Search));
            }

            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var isAscending = parameters.SortDirection.ToLower() == "asc";
                query = parameters.SortBy.ToLower() switch
                {
                    "name" => isAscending ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name),
                    "email" => isAscending ? query.OrderBy(c => c.Email) : query.OrderByDescending(c => c.Email),
                    "phone" => isAscending ? query.OrderBy(c => c.Phone) : query.OrderByDescending(c => c.Phone),
                    _ => query.OrderBy(c => c.Name)
                };
            }
            else
            {
                query = query.OrderBy(c => c.Id);
            }

            var totalData = await query.CountAsync();

            var data = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (data, totalData);
        }

        public async Task<SupplierEntity> GetSupplierByEmail(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task<SupplierEntity> GetSupplierByPhone(string phone)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Phone == phone);
        }
    }
}
