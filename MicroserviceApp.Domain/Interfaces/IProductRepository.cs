using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface IProductRepository : IGenericRepository<ProductEntity>
    {
        Task<IEnumerable<ProductEntity>> GetProductListWithDetailAsync();
        Task<ProductEntity?> GetProductByCodeAsync(string code);
        Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsAsync(QueryParameters parameters);
        Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsActived(int page, int pageSize);
        Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPagedProductsDeActived(int page, int pageSize);
        Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPageProductStockLow(int page, int pageSize);
        Task<(IEnumerable<ProductEntity> Data, int TotalData)> GetPageProductStockOut(int page, int pageSize);

    }
}