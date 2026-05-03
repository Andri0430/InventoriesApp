using MicroserviceApp.Domain.Enums;

namespace MicroserviceApp.Application.DTOs
{
    public class StockOutDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public StockStatus Status { get; set; }
        public string Reason { get; set; }
    }

    public class StockOutDetailDto
    {
        public Guid Id { get; set; }
        public ProductStockOutDto Product { get; set; }
        public int Quantity { get; set; }
        public StockStatus Status { get; set; }
        public string Reason { get; set; }
    }

    public class ProductStockOutDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
    }
}
