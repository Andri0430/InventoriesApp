using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Repositories;

namespace MicroserviceApp.Infrastructure.Persistance
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IProductRepository? _productRepository;
        private ISupplierRepository? _supplierRepository;
        private ICategoryRepository? _categoryRepository;
        private IStockInRepository? _stockInRepository;
        private IStockOutRepository? _stockOutRepository;
        private IUserRepository? _userRepository;
        private IRoleRepository? _roleRepository;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IProductRepository ProductRepository =>
            _productRepository ??= new ProductRepository(_context);

        public ISupplierRepository SupplierRepository =>
            _supplierRepository ??= new SupplierRepository(_context);

        public ICategoryRepository CategoryRepository =>
            _categoryRepository ??= new CategoryRepository(_context);
        public IStockInRepository StockInRepository => 
            _stockInRepository ??= new StockInRepository(_context);
        public IStockOutRepository StockOutRepository => 
            _stockOutRepository ??= new StockOutRepository(_context);
        public IUserRepository UserRepository => 
            _userRepository ??= new UserRepository(_context);

        public IRoleRepository RoleRepository =>
            _roleRepository ??= new RoleRepository(_context);

        public async Task<int> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
