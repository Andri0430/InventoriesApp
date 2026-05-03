using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<UserEntity>
    {
        Task<UserEntity?> GetUserByEmailAsync(string email);
        Task<UserEntity?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}