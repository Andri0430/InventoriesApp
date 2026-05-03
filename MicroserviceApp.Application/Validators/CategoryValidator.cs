using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class CategoryValidator : AbstractValidator<CategoryCreateUpdateDto>
    {
        public CategoryValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Kategori tidak boleh kosong!")
                .MaximumLength(100).WithMessage("Kategori tidak boleh lebih dari 100 karakter!");
        }
    }
}
