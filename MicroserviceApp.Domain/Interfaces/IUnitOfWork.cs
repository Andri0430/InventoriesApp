namespace MicroserviceApp.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository ProductRepository { get; }
        ISupplierRepository SupplierRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        IStockInRepository StockInRepository { get; }
        IStockOutRepository StockOutRepository { get; }
        IUserRepository UserRepository { get; }
        IRoleRepository RoleRepository { get; }
        Task<int> SaveChangeAsync();
    }
}
