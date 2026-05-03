using MicroserviceApp.Domain.Enums;
using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.Domain.Entities
{
    public class StockOutEntity : BaseEntity
    {
        public Guid ProductId { get; protected set; }
        public int Quantity { get; protected set; }
        public StockStatus Status { get; protected set; } = StockStatus.Draft;
        public DateTime DateDraft { get; protected set; } = DateTime.Now;
        public DateTime DateApproved { get; protected set; }
        public DateTime DateCanceled { get; protected set; }
        public string Reason { get; protected set; }

        public ProductEntity Product { get; protected set; }

        protected StockOutEntity() { }

        public StockOutEntity(Guid productId, int quantity, string reason)
        {
            if (productId == Guid.Empty)
                throw new BadRequestExceptions("Produk tidak boleh kosong!");
            if (quantity <= 0)
                throw new BadRequestExceptions("Jumlah harus lebih dari 0!");
            if (string.IsNullOrEmpty(reason))
                throw new BadRequestExceptions("Alasan tidak boleh kosong!");

            ProductId = productId;
            Quantity = quantity;
            Reason = reason;
        }

        public void UpdateStockOut(Guid Id,Guid productId, int quantity, string reason)
        {
            if(Id == Guid.Empty)
                throw new BadRequestExceptions("Id tidak boleh kosong!");
            if (productId == Guid.Empty)
                throw new BadRequestExceptions("Produk tidak boleh kosong!");
            if (quantity <= 0)
                throw new BadRequestExceptions("Jumlah harus lebih dari 0!");
            if (string.IsNullOrEmpty(reason))
                throw new BadRequestExceptions("Alasan tidak boleh kosong!");

            ProductId = productId;
            Quantity = quantity;
            Reason = reason;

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