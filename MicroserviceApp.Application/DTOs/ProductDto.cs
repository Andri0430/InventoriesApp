namespace MicroserviceApp.Application.DTOs
{
    public class ProductCreateUpdateDto
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal SellPrice { get; set; }
        public int MinStock { get; set; }
        public string Unit { get; set; }
    }

    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public ProductCategoryDto Category { get; set; } = new ProductCategoryDto();
        public decimal Price { get; set; }
        public int Stock { get; set; } = 0;
        public string Unit { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ProductDetailDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public ProductCategoryDto Category { get; set; } = new ProductCategoryDto();
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal SellPrice { get; set; }
        public int Stock { get; set; } = 0;
        public int MinStock { get; set; }
        public string Unit { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ProductCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}