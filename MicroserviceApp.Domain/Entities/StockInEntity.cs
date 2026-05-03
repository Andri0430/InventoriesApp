using MicroserviceApp.Domain.Enums;
using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class StockInEntity : BaseEntity
    {
        public Guid ProductId { get; protected set; }
        public Guid SupplierId { get; protected set; }
        public int Quantity { get; protected set; }
        public StockStatus Status { get; protected set; } = StockStatus.Draft;
        public DateTime DateDraft { get; protected set; } = DateTime.Now;
        public DateTime DateApproved { get; protected set; }
        public DateTime DateCanceled { get; protected set; }
        //relasi
        public ProductEntity? Product { get; protected set; }
        public SupplierEntity? Supplier { get; protected set; }

        protected StockInEntity() { }

        public StockInEntity(Guid productId, Guid supplierId, int quantity)
        {
            if (productId == Guid.Empty) throw new BadRequestExceptions("Product tidak boleh kosong!");
            if (supplierId == Guid.Empty) throw new BadRequestExceptions("Supplier tidak boleh kosong!");
            if (quantity <= 0) throw new BadRequestExceptions("Quantity harus lebih dari 0!");

            ProductId = productId;
            SupplierId = supplierId;
            Quantity = quantity;
            Status = StockStatus.Draft;
            DateDraft = DateTime.Now;
        }

        public void UpdateStockIn(Guid productId, Guid supplierId, int quantity)
        {
            if (productId == Guid.Empty) throw new BadRequestExceptions("Product tidak boleh kosong!");
            if (supplierId == Guid.Empty) throw new BadRequestExceptions("Supplier tidak boleh kosong!");
            if (quantity <= 0) throw new BadRequestExceptions("Quantity harus lebih dari 0!");

            ProductId = productId;
            SupplierId = supplierId;
            Quantity = quantity;

            SetUpdatedAt();
        }

        public void UpdateStatus(StockStatus newStatus)
        {
            Status = newStatus;

            if (newStatus == StockStatus.Approved)
            {
                DateApproved = DateTime.Now;
            }
            else if (newStatus == StockStatus.Canceled)
            {
                DateCanceled = DateTime.Now;
            }

            SetUpdatedAt();
        }
    }
}
