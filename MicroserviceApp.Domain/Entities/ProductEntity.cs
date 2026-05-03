using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class ProductEntity : BaseEntity
    {
        public Guid CategoryId { get; protected set; }
        public string Code { get; protected set; }
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public decimal Price { get; protected set; }
        public decimal SellPrice { get; protected set; }
        public int Stock { get; protected set; } = 0;
        public int ReserveStock { get; protected set; } = 0;
        public int MinStock { get; protected set; }
        public string Unit { get; protected set; }
        public bool IsActive { get; protected set; } = true;

        // Navigasi ke Entity lain — untuk EF Core
        public CategoryEntity? Category { get; protected set; }

        public ICollection<StockInEntity> StockIn { get; protected set; } = new List<StockInEntity>();
        public ICollection<StockOutEntity> StockOut { get; protected set; } = new List<StockOutEntity>();


        protected ProductEntity() { }

        public ProductEntity(Guid categoryId, string name, string code, string description, decimal price, decimal sellPrice, int minStock, string unit)
        {
            if (categoryId == Guid.Empty)
                throw new BadRequestExceptions("Category tidak boleh kosong!");
            if (string.IsNullOrEmpty(name))
                throw new BadRequestExceptions("Nama produk tidak boleh kosong!");
            if (string.IsNullOrEmpty(code))
                throw new BadRequestExceptions("Kode produk tidak boleh kosong!");
            if (price <= 0)
                throw new BadRequestExceptions("Harga beli harus lebih dari 0!");
            if (sellPrice <= 0)
                throw new BadRequestExceptions("Harga jual harus lebih dari 0!");
            if (sellPrice < price)
                throw new BadRequestExceptions("Harga jual tidak boleh kurang dari harga beli!");
            if (minStock < 0)
                throw new BadRequestExceptions("Stok minimum tidak boleh negatif!");
            if (string.IsNullOrEmpty(unit))
                throw new BadRequestExceptions("Satuan tidak boleh kosong!");

            CategoryId = categoryId;
            Name = name;
            Code = code;
            Description = description;
            Price = price;
            SellPrice = sellPrice;
            MinStock = minStock;
            Unit = unit;
        }

        public void UpdateProduct(Guid categoryId, string code,string name, string description, decimal price, decimal sellPrice, int minStock, string unit)
        {
            if (code == string.Empty)
                throw new BadRequestExceptions("Code tidak boleh kosong!");
            if (categoryId == Guid.Empty)
                throw new BadRequestExceptions("Category tidak boleh kosong!");
            if (string.IsNullOrEmpty(name))
                throw new BadRequestExceptions("Nama produk tidak boleh kosong!");
            if (price <= 0)
                throw new BadRequestExceptions("Harga beli harus lebih dari 0!");
            if (sellPrice <= 0)
                throw new BadRequestExceptions("Harga jual harus lebih dari 0!");
            if (sellPrice < price)
                throw new BadRequestExceptions("Harga jual tidak boleh kurang dari harga beli!");
            if (minStock < 0)
                throw new BadRequestExceptions("Stok minimum tidak boleh negatif!");
            if (string.IsNullOrEmpty(unit))
                throw new BadRequestExceptions("Satuan tidak boleh kosong!");

            Code = code;
            CategoryId = categoryId;
            Name = name;
            Description = description;
            Price = price;
            SellPrice = sellPrice;
            MinStock = minStock;
            Unit = unit;

            SetUpdatedAt();
        }

        public void UpdatePrice(decimal price)
        {
            if (price <= 0)
                throw new BadRequestExceptions("Harga beli harus lebih dari 0!");
            if (SellPrice < price)
                throw new BadRequestExceptions("Harga jual tidak boleh kurang dari harga beli!");

            Price = price;
            SetUpdatedAt();
        }

        public void UpdateReserveStock(string type, Enums.StockStatus? status,int qty)
        {
            var temp = 0;
            if (qty < 0)
                throw new Exception("Jumlah harus lebih dari 0!");

            if (type == "SI")
            {
                if(status == Enums.StockStatus.Approved)
                {
                    ReserveStock -= qty;
                    AddStock(qty);
                }
                else if (status == Enums.StockStatus.Canceled)
                {
                    ReserveStock -= qty;
                }
                else
                {
                    if (qty > ReserveStock)
                    {
                        temp = qty - ReserveStock;
                        ReserveStock += temp;
                    }
                    else
                    {
                        temp = ReserveStock - qty;
                        ReserveStock -= temp;
                    }
                }
            }
            else
            {
                if(status == Enums.StockStatus.Approved)
                {
                    ReserveStock += qty;
                    ReduceStock(qty);
                }
                else if (status == Enums.StockStatus.Canceled)
                {
                    ReserveStock += qty;
                }
                else
                {
                    if (qty > ReserveStock)
                    {
                        temp = qty - ReserveStock;
                        ReserveStock -= temp;
                    }
                    else
                    {
                        temp = ReserveStock - qty;
                        ReserveStock += temp;
                    }
                }
                SetUpdatedAt();
            }
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new BadRequestExceptions("Jumlah harus lebih dari 0!");
            Stock += quantity;
            SetUpdatedAt();
        }

        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Jumlah harus lebih dari 0!");

            Stock -= quantity;
            SetUpdatedAt();
        }

        public bool IsStockLow() => Stock <= MinStock;

        public bool IsOutOfStock() => Stock == 0;

        public void Activate()
        {
            if (IsActive)
                throw new Exception("Produk sudah aktif!");
            IsActive = true;
            SetUpdatedAt();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new Exception("Produk sudah tidak aktif!");
            IsActive = false;
            SetUpdatedAt();
        }
    }
}