using FluentValidation;
using MicroserviceApp.Application.DTOs;

namespace MicroserviceApp.Application.Validators
{
    public class ProductValidator : AbstractValidator<ProductCreateUpdateDto>
    {
        public ProductValidator()
        {
            RuleFor(p => p.CategoryId)
                .NotEmpty().WithMessage("Kategori produk tidak boleh kosong.");

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Nama produk tidak boleh kosong.")
                .MaximumLength(100).WithMessage("Nama produk maksimal 100 karakter.");

            RuleFor(p => p.Code)
                .NotEmpty().WithMessage("Kode produk tidak boleh kosong.")
                .MaximumLength(50).WithMessage("Kode produk maksimal 50 karakter.");

            RuleFor(p => p.Description)
                .MaximumLength(300).WithMessage("Deskripsi produk maksimal 300 karakter.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Harga beli harus lebih dari 0.");

            RuleFor(p => p.SellPrice)
                .GreaterThan(0).WithMessage("Harga jual harus lebih dari 0.")
                .GreaterThanOrEqualTo(p => p.Price)
                .WithMessage("Harga jual tidak boleh lebih rendah dari harga beli.");

            RuleFor(p => p.MinStock)
                .GreaterThanOrEqualTo(0).WithMessage("Stok minimum produk harus lebih besar atau sama dengan 0.");

            RuleFor(p => p.Unit)
                .NotEmpty().WithMessage("Satuan produk tidak boleh kosong.")
                .MaximumLength(20).WithMessage("Satuan produk maksimal 20 karakter.");
        }
    }
}
