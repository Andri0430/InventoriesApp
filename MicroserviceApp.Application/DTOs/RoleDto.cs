namespace MicroserviceApp.Application.DTOs
{
    public class RoleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class RoleCreateUpdateDto
    {
        public string Name { get; set; }
    }
}
