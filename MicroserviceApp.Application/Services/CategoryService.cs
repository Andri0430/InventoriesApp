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
    public class CategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CategoryCreateUpdateDto> _validator;
        private readonly CacheService _cacheService;
        private const string CacheKeyPaged = "categories:paged";

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CategoryCreateUpdateDto> validator, CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(Guid id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (category == null)
                throw new NotFoundExceptions($"Category with id : {id} not found");

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task AddCategoryAsync(CategoryCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var getCategoryByName = await _unitOfWork.CategoryRepository.GetCategoryByNameAsync(dto.Name);
            if (getCategoryByName != null)
                throw new BadRequestExceptions($"Category with name : {dto.Name} already exists");

            var createCategory = new CategoryEntity(dto.Name);

            await _unitOfWork.CategoryRepository.AddAsync(createCategory);
            await _unitOfWork.SaveChangeAsync();

            await _cacheService.RemoveByPrefixAsync(CacheKeyPaged);
        }

        public async Task UpdateCateogryAsync(Guid id, CategoryCreateUpdateDto dto)
        {
            var existingCategory = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (existingCategory == null)
                throw new NotFoundExceptions($"Category with id : {id} not found");

            if (existingCategory.Name != dto.Name)
            {
                var getCategoryByName = await _unitOfWork.CategoryRepository.GetCategoryByNameAsync(dto.Name);
                if (getCategoryByName != null)
                    throw new BadRequestExceptions($"Category with name : {dto.Name} already exists");
            }

            await ValidationHelper.ValidateAsync(_validator, dto);
            existingCategory.UpdateName(dto.Name);

            _unitOfWork.CategoryRepository.Update(existingCategory);
            await _unitOfWork.SaveChangeAsync();

            await _cacheService.RemoveByPrefixAsync(CacheKeyPaged);
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            var existingCategory = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (existingCategory == null) throw new NotFoundExceptions($"Category with id : {id} not found");

            _unitOfWork.CategoryRepository.Delete(existingCategory);
            await _unitOfWork.SaveChangeAsync();

            await _cacheService.RemoveByPrefixAsync(CacheKeyPaged);
        }

        public async Task<PagedResult<CategoryDto>> GetPageCategoriesAsync(QueryParameters parameters)
        {
            var cacheKey = $"categories:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<CategoryDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.CategoryRepository.GetPagedCategoriesAsync(parameters);
            var mappedDate = _mapper.Map<IEnumerable<CategoryDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<CategoryDto>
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
    }
}