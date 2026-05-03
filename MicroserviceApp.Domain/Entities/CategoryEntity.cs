using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class CategoryEntity : BaseEntity
    {
        public string Name { get; protected set; }
        public ICollection<ProductEntity> Products { get; protected set; } = new List<ProductEntity>();
        protected CategoryEntity() { }
        public CategoryEntity(string name)
        {
            if (string.IsNullOrEmpty(name)) throw new BadRequestExceptions("Category name cannot be empty.");
            Name = name;
        }
        public void UpdateName(string newName)
        {
            if (string.IsNullOrEmpty(newName)) throw new BadRequestExceptions("Category name cannot be empty.");
            Name = newName;
            SetUpdatedAt();
        }
    }
}
