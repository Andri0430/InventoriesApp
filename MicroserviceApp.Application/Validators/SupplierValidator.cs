using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class SupplierValidator : AbstractValidator<SupplierCreateUpdateDto>
    {
        public SupplierValidator()
        {
            RuleFor(s => s.Name).NotEmpty().WithMessage("Supplier name is required")
                 .MaximumLength(100).WithMessage("Supplier name must not exceed 100 characters");
            RuleFor(s => s.Phone)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^(?:\+62|62|0)8[1-9][0-9]{7,11}$")
                .WithMessage("Format nomor telepon tidak valid (Gunakan 08..., 628..., atau +628...)");
            RuleFor(s => s.Email).NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(s => s.Address).MaximumLength(200).WithMessage("Address must not exceed 200 characters");
        }
    }
}
