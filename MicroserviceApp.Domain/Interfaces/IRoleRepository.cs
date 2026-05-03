using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface IRoleRepository : IGenericRepository<RoleEntity>
    {
        Task<(IEnumerable<RoleEntity> Data, int TotalData)> GetPagedRoleAsync(QueryParameters parameters);
        Task<RoleEntity> GetRoleByNameAsync(string name);
    }
}
