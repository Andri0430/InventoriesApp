using AutoMapper;
using FluentValidation;
using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Helpers;
using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Exceptions;
using MicroserviceApp.Domain.Interfaces;

namespace MicroserviceApp.Application.Services
{
    public class ProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductCreateUpdateDto> _validator;
        private readonly CacheService _cacheService;
        private const string cacheKeyPage = "products:page";

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<ProductCreateUpdateDto> validator,CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;
        }

        public async Task<ProductDetailDto> GetProductByIdAsync(Guid id)
        {
            var existingProduct = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (existingProduct == null) 
                throw new NotFoundExceptions("Product not found");

            var getProductByCode = await _unitOfWork.ProductRepository.GetProductByCodeAsync(existingProduct.Code);
            if (getProductByCode == null)
                throw new NotFoundExceptions("Product Not Found");

            return _mapper.Map<ProductDetailDto>(getProductByCode);
        }

        public async Task<ProductDetailDto> GetProductsByCodeAsync(string code)
        {
            var product = await _unitOfWork.ProductRepository.GetProductByCodeAsync(code);

            if (product == null)
                throw new NotFoundExceptions($"Product with code : {code} not found");

            return _mapper.Map<ProductDetailDto>(product);
        }

        public async Task<PagedResult<ProductDto>> GetPageProductAsync(QueryParameters parameters)
        {
            var cacheKey = $"products:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<ProductDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.ProductRepository.GetPagedProductsAsync(parameters);
            var mappedDate = _mapper.Map<IEnumerable<ProductDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<ProductDto>
            {
                Data = mappedDate,
                TotalData = totalData,
                TotalPages = totalPages,
                CurrentPage = parameters.Page,
                PageSize = parameters.PageSize,
                HasNextPage = parameters.Page < totalPages,
                HasPreviousPage = parameters.Page > 1
            };

            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }

        public async Task<PagedResult<ProductDto>> GetProductsStatusActivedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var (data, totalData) = await _unitOfWork.ProductRepository.GetPagedProductsActived(page, pageSize);
            if (data == null || !data.Any())
                throw new NotFoundExceptions("No active products found");

            var mappedData = _mapper.Map<IEnumerable<ProductDto>>(data);

            return new PagedResult<ProductDto>
            {
                Data = mappedData,
                TotalData = totalData,
                TotalPages = (int)Math.Ceiling((double)totalData / pageSize),
                CurrentPage = page,
                PageSize = pageSize,
                HasNextPage = page < (int)Math.Ceiling((double)totalData / pageSize),
                HasPreviousPage = page > 1
            };
        }

        public async Task<PagedResult<ProductDto>> GetProductsStatusDeActivedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var (data, total) = await _unitOfWork.ProductRepository.GetPagedProductsDeActived(page, pageSize);
            if (data == null || !data.Any()) 
                throw new NotFoundExceptions("No deactive products found");

            var mappedData = _mapper.Map<IEnumerable<ProductDto>>(data);

            return new PagedResult<ProductDto>
            {
                Data = mappedData,
                TotalData = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize),
                CurrentPage = page,
                PageSize = pageSize,
                HasNextPage = page < (int)Math.Ceiling((double)total / pageSize),
                HasPreviousPage = page > 1
            };
        }

        public async Task<PagedResult<ProductDto>> ProductsStockLowAsync(int page, int pageSize)
        {
            if(page <= 0) page = 1;
            if(pageSize <= 0) pageSize = 10;

            var(data,totalData) = await _unitOfWork.ProductRepository.GetPageProductStockLow(page, pageSize);
            if (data == null || !data.Any()) 
                throw new NotFoundExceptions("No products with low stock found");

            var mappedData = _mapper.Map<IEnumerable<ProductDto>>(data);

            return new PagedResult<ProductDto>
            {
                Data = mappedData,
                TotalData = totalData,
                TotalPages = (int)Math.Ceiling((double)totalData / pageSize),
                CurrentPage = page,
                PageSize = pageSize,
                HasNextPage = page < (int)Math.Ceiling((double)totalData / pageSize),
                HasPreviousPage = page > 1
            };
        }

        public async Task<PagedResult<ProductDto>> ProductsOutOfStockAsync(int page, int pageSize)
        {
            if(page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var (data, totalData) = await _unitOfWork.ProductRepository.GetPageProductStockOut(page, pageSize);
            if (data == null || !data.Any()) 
                throw new NotFoundExceptions("No out of stock products found");

            var mappedData = _mapper.Map<IEnumerable<ProductDto>>(data);

            return new PagedResult<ProductDto>
            {
                Data = mappedData,
                TotalData = totalData,
                TotalPages = (int)Math.Ceiling((double)totalData / pageSize),
                CurrentPage = page,
                PageSize = pageSize,
                HasNextPage = page < (int)Math.Ceiling((double)totalData / pageSize),
                HasPreviousPage = page > 1
            };
        }

        public async Task AddProductAsync(ProductCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null) throw new BadRequestExceptions("Category not found");

            var existingProduct = await _unitOfWork.ProductRepository.GetProductByCodeAsync(dto.Code);
            if (existingProduct != null) throw new BadRequestExceptions("Product code already exists");

            var createProduct = new ProductEntity(
                dto.CategoryId,
                dto.Name,
                dto.Code,
                dto.Description,
                dto.Price,
                dto.SellPrice,
                dto.MinStock,
                dto.Unit
            );

            await _unitOfWork.ProductRepository.AddAsync(createProduct);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task UpdateProductAsync(Guid id, ProductCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingProduct = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (existingProduct == null) throw new NotFoundExceptions("Product not found");

            var existingCategory = await _unitOfWork.CategoryRepository.GetByIdAsync(dto.CategoryId);
            if (existingCategory == null) throw new NotFoundExceptions("Category not found");

            if (dto.Code != null && existingProduct.Code != dto.Code)
            {
                var productWithSameCode = await _unitOfWork.ProductRepository.GetProductByCodeAsync(dto.Code);
                if (productWithSameCode != null) throw new BadRequestExceptions("Product code already exists");
            }

            existingProduct.UpdateProduct(
                dto.CategoryId,
                dto.Code,
                dto.Name,
                dto.Description,
                dto.Price,
                dto.SellPrice,
                dto.MinStock,
                dto.Unit
            );

            _unitOfWork.ProductRepository.Update(existingProduct);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var existingProduct = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (existingProduct == null)
                throw new NotFoundExceptions("Product not found");

            _unitOfWork.ProductRepository.Delete(existingProduct);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }
    }
}