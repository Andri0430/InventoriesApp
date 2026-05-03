using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface IStockOutRepository : IGenericRepository<StockOutEntity>
    {
        Task<IEnumerable<StockOutEntity>> GetStockOutByProductCode(string productCode);
        Task<IEnumerable<StockOutEntity>> GetAllStockOutWithDetailAsync();
        Task<(IEnumerable<StockOutEntity> Data, int TotalData)> GetPagedStockOutAsync(QueryParameters parameters);
    }
}
