using MicroserviceApp.Domain.Enums;

namespace MicroserviceApp.Application.DTOs
{
    public class StockInDto
    {
        public Guid Id { get; set; }
        public ProductStockInDto Product { get; set; }
        public SupplierStockInDto Supplier { get; set; }
        public int Quantity { get; set; }
        public StockStatus Status { get; set; }
        public DateTime DateDraft { get; set; } = DateTime.Now;
        public DateTime DateApproved { get; set; }
        public DateTime DateCanceled { get; set; }
    }

    public class ProductStockInDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
    }

    public class SupplierStockInDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class StockInCreateUpdateDto
    {
        public Guid ProductId { get; set; }
        public Guid SupplierId { get; set; }
        public int Quantity { get; set; }
    }
}
