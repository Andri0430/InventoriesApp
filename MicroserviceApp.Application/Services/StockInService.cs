using AutoMapper;
using FluentValidation;
using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Helpers;
using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Exceptions;
using MicroserviceApp.Domain.Interfaces;

namespace MicroserviceApp.Application.Services
{
    public class StockInService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<StockInCreateUpdateDto> _validator;
        private readonly CacheService _cacheService;
        private const string cacheKeyPage = "stock-in:page";

        public StockInService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<StockInCreateUpdateDto> validator,CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;
        }

        public async Task<PagedResult<StockInDto>> GetPagedStockInAsync(QueryParameters parameters)
        {
            var cacheKey = $"stock-in:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<StockInDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.StockInRepository.GetPagedStockInAsync(parameters);
            if (!data.Any()) throw new NotFoundExceptions("No stock-in records found");

            var mappedData = _mapper.Map<IEnumerable<StockInDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<StockInDto>
            {
                Data = mappedData,
                TotalData = totalData,
                TotalPages = totalPages,
                CurrentPage = parameters.Page,
                PageSize = parameters.PageSize,
                HasNextPage = parameters.Page < totalPages,
                HasPreviousPage = parameters.Page > 1
            };

            return result;
        }

        public async Task<StockInDto> GetDetailStockIn(Guid id)
        {
            var stockIn = await _unitOfWork.StockInRepository.GetAllStockInWithDetailsAsync();
            var stockInDetail = stockIn.FirstOrDefault(s => s.Id == id);

            if (stockInDetail == null) throw new NotFoundExceptions($"StockIn with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(stockInDetail.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {stockInDetail.Id} not found");

            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(stockInDetail.SupplierId);
            if (supplier == null) throw new NotFoundExceptions($"Supplier with id : {stockInDetail.SupplierId} not found");

            return _mapper.Map<StockInDto>(stockInDetail);
        }

        public async Task AddStockInAsync(StockInCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
                throw new NotFoundExceptions($"Product with id : {dto.ProductId} not found");

            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(dto.SupplierId);
            if (supplier == null)
                throw new NotFoundExceptions($"Supplier with id : {dto.SupplierId} not found");

            var stockInList = await _unitOfWork.StockInRepository.GetAllStockInWithDetailsAsync();
            var stockInByProductId = stockInList
                .Where(s => s.ProductId == dto.ProductId && s.Status == Domain.Enums.StockStatus.Draft).ToList();

            if (stockInByProductId.Count() > 0)
                throw new NotFoundExceptions($"Draft stock-in records found for product with id : {dto.ProductId}");

            var createStockIn = new Domain.Entities.StockInEntity(
                dto.ProductId,
                dto.SupplierId,
                dto.Quantity
            );

            product.UpdateReserveStock("SI", null, dto.Quantity);
            _unitOfWork.ProductRepository.Update(product);

            await _unitOfWork.StockInRepository.AddAsync(createStockIn);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task UpdateStockInAsync(Guid id, StockInCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingStockIn = await _unitOfWork.StockInRepository.GetByIdAsync(id);
            if (existingStockIn == null) throw new NotFoundExceptions($"StockIn with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {dto.ProductId} not found");

            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(dto.SupplierId);
            if (supplier == null) throw new NotFoundExceptions($"Supplier with id : {dto.SupplierId} not found");

            var stockInList = await _unitOfWork.StockInRepository.GetAllStockInWithDetailsAsync();
            var stockInByProductId = stockInList
                .Where(s => s.ProductId == dto.ProductId && s.Status == Domain.Enums.StockStatus.Draft && s.Id != id).ToList();
            if (stockInByProductId.Count() > 0)
                throw new BadRequestExceptions($"Draft stock-in records found for transaction id {stockInByProductId[0].Id}");

            if (existingStockIn.Status == Domain.Enums.StockStatus.Draft)
            {
                if (dto.Quantity <= 0)
                    throw new BadRequestExceptions("Quantity harus lebih dari 0!");

                product.UpdateReserveStock("SI", null, dto.Quantity);
                existingStockIn.UpdateStockIn(dto.ProductId, dto.SupplierId, dto.Quantity);

                _unitOfWork.ProductRepository.Update(product);
                _unitOfWork.StockInRepository.Update(existingStockIn);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-in records with draft status can be updated. StockIn with id : {id} has status {existingStockIn.Status}");
            }
        }

        public async Task UpdateStatus(Guid id, string status)
        {
            var existingStockIn = await _unitOfWork.StockInRepository.GetByIdAsync(id);
            if (existingStockIn == null) throw new NotFoundExceptions($"StockIn with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(existingStockIn.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {existingStockIn.ProductId} not found");

            if (existingStockIn.Status == Domain.Enums.StockStatus.Draft)
            {
                if (status == Domain.Enums.StockStatus.Approved.ToString())
                {
                    existingStockIn.UpdateStatus(Domain.Enums.StockStatus.Approved);
                    product.UpdateReserveStock("SI", Domain.Enums.StockStatus.Approved, existingStockIn.Quantity);
                }
                else if (status == Domain.Enums.StockStatus.Canceled.ToString())
                {
                    existingStockIn.UpdateStatus(Domain.Enums.StockStatus.Canceled);
                    product.UpdateReserveStock("SI", Domain.Enums.StockStatus.Canceled, existingStockIn.Quantity);
                }
                else
                {
                    throw new NotFoundExceptions($"Invalid status value : {status}. Valid values are 'Approved' or 'Canceled'.");
                }

                _unitOfWork.ProductRepository.Update(product);
                _unitOfWork.StockInRepository.Update(existingStockIn);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-in records with draft status can be updated. StockIn with id : {id} has status {existingStockIn.Status}");
            }
        }

        public async Task DeleteStockInAsync(Guid id)
        {
            var existingStockIn = await _unitOfWork.StockInRepository.GetByIdAsync(id);
            if (existingStockIn == null)
                throw new NotFoundExceptions($"StockIn with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(existingStockIn.ProductId);
            if (product == null)
                throw new NotFoundExceptions($"Product with id : {existingStockIn.ProductId} not found");

            if (existingStockIn.Status == Domain.Enums.StockStatus.Canceled)
            {
                _unitOfWork.StockInRepository.Delete(existingStockIn);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-in records with canceled status can be deleted. StockIn with id : {id} has status {existingStockIn.Status}");
            }
        }
    }
}