using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<CategoryEntity>
    {
        Task<CategoryEntity?> GetCategoryByNameAsync(string name);
        Task<(IEnumerable<CategoryEntity> Data, int TotalData)> GetPagedCategoriesAsync(QueryParameters parameters);
    }
}