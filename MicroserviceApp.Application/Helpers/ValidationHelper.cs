using FluentValidation;

namespace MicroserviceApp.Application.Helpers
{
    public static class ValidationHelper
    {
        public static async Task ValidateAsync<T>(IValidator<T> validator, T dto)
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                throw new ValidationException(string.Join("; ", errors));
            }
        }
    }
}