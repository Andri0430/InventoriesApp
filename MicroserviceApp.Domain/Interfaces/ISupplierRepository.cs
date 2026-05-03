using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface ISupplierRepository : IGenericRepository<SupplierEntity>
    {
        Task<SupplierEntity> GetSupplierByEmail(string email);
        Task<SupplierEntity> GetSupplierByPhone(string phone);
        Task<(IEnumerable<SupplierEntity> Data, int TotalData)> GetPagedSuppliersAsync(QueryParameters parameters);
    }
}