namespace MicroserviceApp.Application.DTOs
{
    public record CategoryListDto(Guid Id, string Name);

    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CategoryCreateUpdateDto
    {
        public string Name { get; set; }
    }
}
