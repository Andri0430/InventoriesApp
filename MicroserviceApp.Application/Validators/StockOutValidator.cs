using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class StockOutValidator : AbstractValidator<StockOutDto>
    {
        public StockOutValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Produk tidak boleh kosong!");
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Jumlah harus lebih dari 0!");
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Alasan tidak boleh kosong!");
        }
    }
}
