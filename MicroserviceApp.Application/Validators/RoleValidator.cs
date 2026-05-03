using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class RoleValidator : AbstractValidator<RoleCreateUpdateDto>
    {
        public RoleValidator()
        {
            RuleFor(r => r.Name)
                .NotEmpty().WithMessage("Role tidak boleh kosong!")
                .MaximumLength(50).WithMessage("Role tidak boleh lebih dari 50 karakter!");
        }
    }
}