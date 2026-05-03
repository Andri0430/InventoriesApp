using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class StockInValidator : AbstractValidator<StockInCreateUpdateDto>
    {
        public StockInValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Produk tidak boleh kosong!");
            RuleFor(x => x.SupplierId)
                .NotEmpty().WithMessage("Supplier tidak boleh kosong!");
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Jumlah harus lebih dari 0!");
        }
    }
}
