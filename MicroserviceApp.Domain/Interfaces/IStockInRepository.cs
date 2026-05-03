using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface IStockInRepository : IGenericRepository<StockInEntity>
    {
        Task<IEnumerable<StockInEntity>> GetAllStockInWithDetailsAsync();
        Task<(IEnumerable<StockInEntity> Data, int TotalData)> GetPagedStockInAsync(QueryParameters parameters);
    }
}
