using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public Guid RoleId { get; protected set; }
        public string Name { get; protected set; }
        public string Email { get; protected set; }
        public string PasswordHash { get; protected set; }
        public string? RefreshToken { get; protected set; }
        public DateTime? RefreshTokenExpiry { get; protected set; }
        public bool IsActive { get; protected set; } = true;

        public RoleEntity Role { get; protected set; }
        protected UserEntity() { }

        public UserEntity(Guid roleId, string name, string email, string passwordHash)
        {
            if (roleId == Guid.Empty) throw new BadRequestExceptions("Role tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(name)) throw new BadRequestExceptions("Nama tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(email)) throw new BadRequestExceptions("Email tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new BadRequestExceptions("Password tidak boleh kosong!");

            RoleId = roleId;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        public void Update(Guid roleId, string name, string email, string passwordHash, bool isActive)
        {
            if (roleId == Guid.Empty) throw new BadRequestExceptions("Role tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(name)) throw new BadRequestExceptions("Nama tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(email)) throw new BadRequestExceptions("Email tidak boleh kosong!");
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new BadRequestExceptions("Password tidak boleh kosong!");
            RoleId = roleId;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            IsActive = isActive;
            SetUpdatedAt();
        }

        public void SetRefreshToken(string token, DateTime expiry)
        {
            RefreshToken = token;
            RefreshTokenExpiry = expiry;
        }

        public void DeActived()
        {
            if (!IsActive)
                throw new BadRequestExceptions("User sudah tidak aktif!");
            IsActive = false;
            SetUpdatedAt();
        }

        public void Activate()
        {
            if (IsActive)
                throw new BadRequestExceptions("User sudah aktif!");
            IsActive = true;
            SetUpdatedAt();
        }
    }
}