using AutoMapper;
using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Domain.Entities;

namespace MicroserviceApp.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //category
            CreateMap<CategoryEntity, CategoryListDto>();
            CreateMap<CategoryEntity, CategoryDto>();

            //supplier
            CreateMap<SupplierEntity, SupplierDto>();
            CreateMap<SupplierCreateUpdateDto, SupplierEntity>();

            //product
            CreateMap<CategoryEntity, ProductCategoryDto>();
            CreateMap<ProductEntity, ProductDto>();
            CreateMap<ProductEntity, ProductDetailDto>();

            //stock-in
            CreateMap<ProductEntity, ProductStockInDto>();
            CreateMap<SupplierEntity, SupplierStockInDto>();
            CreateMap<StockInEntity, StockInDto>();
            CreateMap<StockInCreateUpdateDto, StockInEntity>();

            //stock-out
            CreateMap<ProductEntity, StockOutDetailDto>();
            CreateMap<StockOutEntity, StockOutDetailDto>();
            CreateMap<StockOutEntity, StockOutDto>();

            //role
            CreateMap<RoleEntity, RoleDto>();
        }
    }
}