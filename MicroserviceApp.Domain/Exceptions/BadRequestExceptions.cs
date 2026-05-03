namespace MicroserviceApp.Domain.Exceptions
{
    public class BadRequestExceptions : Exception
    {
        public BadRequestExceptions(string message) : base(message) { }
    }
}
