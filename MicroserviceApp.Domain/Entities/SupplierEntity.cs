using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class SupplierEntity : BaseEntity
    {
        public string Name {get; protected set; }
        public string Phone { get; protected set; }
        public string Email { get; protected set; }
        public string Address { get; protected set; }
        public ICollection<StockInEntity> StockIn { get; protected set; } = new List<StockInEntity>();
        protected SupplierEntity() { }

        public SupplierEntity(string name, string phone, string email, string address)
        {
            if (string.IsNullOrEmpty(name)) throw new BadRequestExceptions("Supplier name cannot be empty.");
            if (string.IsNullOrEmpty(phone)) throw new BadRequestExceptions("Supplier phone cannot be empty.");
            if (string.IsNullOrEmpty(email)) throw new BadRequestExceptions("Supplier email cannot be empty.");
            if (string.IsNullOrEmpty(address)) throw new BadRequestExceptions("Supplier address cannot be empty.");

            Name = name;
            Phone = phone;
            Email = email;
            Address = address;
        }

        public void UpdateSupplier(string newName, string newPhone, string newEmail, string newAddress)
        {
            if (string.IsNullOrEmpty(newName)) 
                throw new BadRequestExceptions("Supplier name cannot be empty.");
            if (string.IsNullOrEmpty(newPhone)) 
                throw new BadRequestExceptions("Supplier phone cannot be empty.");
            if (string.IsNullOrEmpty(newEmail)) 
                throw new BadRequestExceptions("Supplier email cannot be empty.");
            if (string.IsNullOrEmpty(newAddress)) 
                throw new BadRequestExceptions("Supplier address cannot be empty.");

            Name = newName;
            Phone = newPhone;
            Email = newEmail;
            Address = newAddress;

            SetUpdatedAt();
        }
    }
}