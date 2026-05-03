using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class RoleEntity : BaseEntity
    {
        public string Name { get; protected set; }
        public ICollection<UserEntity> Users { get; protected set; } = new List<UserEntity>();
        protected RoleEntity() { }
        public RoleEntity(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new BadRequestExceptions("Nama tidak boleh kosong!");
            Name = name;
        }

        public void Update(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new BadRequestExceptions("Nama tidak boleh kosong!");
            Name = name;
            SetUpdatedAt();
        }
    }
}
