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
    public class SupplierService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<SupplierCreateUpdateDto> _validator;
        private readonly CacheService _cacheService;
        private const string cachePageKey = "suppliers:page";

        public SupplierService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<SupplierCreateUpdateDto> validator,CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;
        }

        public async Task<SupplierDto> GetSupplierByIdAsync(Guid id)
        {
            var existingSupplier = await _unitOfWork.SupplierRepository.GetByIdAsync(id);
            if (existingSupplier == null)
                throw new NotFoundExceptions($"Supplier with id : {id} not found");
            return _mapper.Map<SupplierDto>(existingSupplier);
        }

        public async Task<PagedResult<SupplierDto>> GetPagedSupplierAsync(QueryParameters parameters)
        {
            var cacheKey = $"suppliers:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<SupplierDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.SupplierRepository.GetPagedSuppliersAsync(parameters);
            var mappedDate = _mapper.Map<IEnumerable<SupplierDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<SupplierDto>
            {
                Data = mappedDate,
                TotalData = totalData,
                TotalPages = totalPages,
                CurrentPage = parameters.Page,
                PageSize = parameters.PageSize,
                HasNextPage = parameters.Page < totalPages,
                HasPreviousPage = parameters.Page > 1
            };

            return result;
        }

        public async Task AddSupplierAsync(SupplierCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingSupplierByEmail = await _unitOfWork.SupplierRepository.GetSupplierByEmail(dto.Email);
            if (existingSupplierByEmail != null)
                throw new BadRequestExceptions($"Supplier with email : {dto.Email} already exists");

            var existingSupplierByPhone = await _unitOfWork.SupplierRepository.GetSupplierByPhone(dto.Phone);
            if (existingSupplierByPhone != null)
                throw new BadRequestExceptions($"Supplier with phone : {dto.Phone} already exists");


            var createSupplier = new SupplierEntity(dto.Name, dto.Phone, dto.Email, dto.Address);

            await _unitOfWork.SupplierRepository.AddAsync(createSupplier);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cachePageKey);
        }

        public async Task UpdateSupplierAsync(Guid id, SupplierCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingSupplier = await _unitOfWork.SupplierRepository.GetByIdAsync(id);
            if (existingSupplier == null)
                throw new NotFoundExceptions($"Supplier with id : {id} not found");

            var existingSupplierByEmail = await _unitOfWork.SupplierRepository.GetSupplierByEmail(dto.Email);
            if (existingSupplierByEmail != null && existingSupplierByEmail.Id != id)
                throw new BadRequestExceptions($"Supplier with email : {dto.Email} already exists");

            var existingSupplierByPhone = await _unitOfWork.SupplierRepository.GetSupplierByPhone(dto.Phone);
            if (existingSupplierByPhone != null && existingSupplierByPhone.Id != id)
                throw new BadRequestExceptions($"Supplier with phone : {dto.Phone} already exists");

            existingSupplier.UpdateSupplier(dto.Name, dto.Phone, dto.Email, dto.Address);

            _unitOfWork.SupplierRepository.Update(existingSupplier);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cachePageKey);

        }

        public async Task DeleteSupplierAsync(Guid id)
        {
            var existingSupplier = await _unitOfWork.SupplierRepository.GetByIdAsync(id);
            if (existingSupplier == null)
                throw new NotFoundExceptions($"Supplier with id : {id} not found");

            _unitOfWork.SupplierRepository.Delete(existingSupplier);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cachePageKey);
        }
    }
}