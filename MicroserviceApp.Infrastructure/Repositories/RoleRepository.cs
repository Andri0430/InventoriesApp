using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class RoleRepository : GenericRepository<RoleEntity>, IRoleRepository
    {
        public RoleRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<RoleEntity> Data, int TotalData)> GetPagedRoleAsync(QueryParameters parameters)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                query = query.Where(c => c.Name.Contains(parameters.Search));
            }

            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var isAscending = parameters.SortDirection.ToLower() == "asc";
                query = parameters.SortBy.ToLower() switch
                {
                    "name" => isAscending ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name),
                    _ => query.OrderBy(c => c.Name)
                };
            }
            else
            {
                query = query.OrderBy(c => c.Id);
            }

            var totalData = query.Count();

            var data = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (data, totalData);
        }

        public async Task<RoleEntity> GetRoleByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.Name.ToLower().Trim() == name.ToLower().Trim());
        }
    }
}
