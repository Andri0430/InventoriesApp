using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Interfaces;
using MicroserviceApp.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<UserEntity>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }
        public async Task<UserEntity?> GetUserByEmailAsync(string email)
        {
            return await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserEntity?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }
    }
}
