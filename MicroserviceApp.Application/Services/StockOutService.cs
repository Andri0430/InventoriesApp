using AutoMapper;
using FluentValidation;
using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Helpers;
using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Exceptions;
using MicroserviceApp.Domain.Interfaces;

namespace MicroserviceApp.Application.Services
{
    public class StockOutService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<StockOutDto> _validator;
        private readonly CacheService _cacheService;
        private const string cacheKeyPage = "stock-out:page";

        public StockOutService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<StockOutDto> validator, CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;

        }

        public async Task<PagedResult<StockOutDetailDto>> GetPagedStockOutAsync(QueryParameters parameters)
        {
            var cacheKey = $"stock-out:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<StockOutDetailDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.StockOutRepository.GetPagedStockOutAsync(parameters);
            if (!data.Any()) throw new NotFoundExceptions("No stock-out records found");

            var mappedData = _mapper.Map<IEnumerable<StockOutDetailDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<StockOutDetailDto>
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

        public async Task<StockOutDetailDto> GetDetailStockOutById(Guid id)
        {
            var stockOut = await _unitOfWork.StockOutRepository.GetByIdAsync(id);
            if (stockOut == null) throw new NotFoundExceptions($"StockOut with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(stockOut.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {stockOut.ProductId} not found");

            return _mapper.Map<StockOutDetailDto>(stockOut);
        }

        public async Task AddStockOutAsync(StockOutDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {dto.ProductId} not found");

            var stockOutList = await _unitOfWork.StockOutRepository.GetAllStockOutWithDetailAsync();
            var stockOutByProductId = stockOutList
                .Where(s => s.ProductId == dto.ProductId && s.Status == Domain.Enums.StockStatus.Draft).ToList();

            if (stockOutByProductId.Count() > 0)
                throw new NotFoundExceptions($"Draft stock-out records found for product with id : {dto.ProductId}");

            var createStockOut = new Domain.Entities.StockOutEntity(
                dto.ProductId,
                dto.Quantity,
                dto.Reason
            );

            product.UpdateReserveStock("SO", null, dto.Quantity);
            _unitOfWork.ProductRepository.Update(product);

            await _unitOfWork.StockOutRepository.AddAsync(createStockOut);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task UpdateStockOutAsync(Guid id, StockOutDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingStockOut = await _unitOfWork.StockOutRepository.GetByIdAsync(id);
            if (existingStockOut == null) throw new NotFoundExceptions($"Stock-Out with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(existingStockOut.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {existingStockOut.ProductId} not found");

            var stockOutList = await _unitOfWork.StockOutRepository.GetAllStockOutWithDetailAsync();
            var stockOutByProductId = stockOutList
                .Where(s => s.ProductId == dto.ProductId && s.Status == Domain.Enums.StockStatus.Draft && s.Id != id).ToList();
            if (stockOutByProductId.Count() > 0)
                throw new BadRequestExceptions($"Draft stock-out records found for transaction id {stockOutByProductId[0].Id}");

            if (existingStockOut.Status == Domain.Enums.StockStatus.Draft)
            {
                if (dto.Quantity <= 0)
                    throw new NotFoundExceptions("Quantity harus lebih dari 0!");

                product.UpdateReserveStock("SO", null, dto.Quantity);
                existingStockOut.UpdateStockOut(id, dto.ProductId, dto.Quantity, dto.Reason);

                _unitOfWork.ProductRepository.Update(product);
                _unitOfWork.StockOutRepository.Update(existingStockOut);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-out records with draft status can be updated. StockIn with id : {id} has status {existingStockOut.Status}");
            }
        }

        public async Task UpdateStatus(Guid id, string status)
        {
            var existingStockOut = await _unitOfWork.StockOutRepository.GetByIdAsync(id);
            if (existingStockOut == null) throw new NotFoundExceptions($"Stock-Out with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(existingStockOut.ProductId);
            if (product == null) throw new NotFoundExceptions($"Product with id : {existingStockOut.ProductId} not found");

            if (existingStockOut.Status == Domain.Enums.StockStatus.Draft)
            {
                if (status == Domain.Enums.StockStatus.Approved.ToString())
                {
                    existingStockOut.UpdateStatus(Domain.Enums.StockStatus.Approved);
                    product.UpdateReserveStock("SO", Domain.Enums.StockStatus.Approved, existingStockOut.Quantity);
                }
                else if (status == Domain.Enums.StockStatus.Canceled.ToString())
                {
                    existingStockOut.UpdateStatus(Domain.Enums.StockStatus.Canceled);
                    product.UpdateReserveStock("SO", Domain.Enums.StockStatus.Canceled, existingStockOut.Quantity);
                }
                else
                {
                    throw new NotFoundExceptions($"Invalid status value : {status}. Valid values are 'Approved' or 'Canceled'.");
                }

                _unitOfWork.ProductRepository.Update(product);
                _unitOfWork.StockOutRepository.Update(existingStockOut);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-in records with draft status can be updated. StockIn with id : {id} has status {existingStockOut.Status}");
            }
        }

        public async Task DeleteStockOutAsync(Guid id)
        {
            var existingStockOut = await _unitOfWork.StockOutRepository.GetByIdAsync(id);
            if (existingStockOut == null)
                throw new NotFoundExceptions($"Stock-Out with id : {id} not found");

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(existingStockOut.ProductId);
            if (product == null)
                throw new NotFoundExceptions($"Product with id : {existingStockOut.ProductId} not found");

            if (existingStockOut.Status == Domain.Enums.StockStatus.Canceled)
            {
                _unitOfWork.StockOutRepository.Delete(existingStockOut);
                await _unitOfWork.SaveChangeAsync();
                await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
            }
            else
            {
                throw new NotFoundExceptions($"Only stock-out records with canceled status can be deleted. StockIn with id : {id} has status {existingStockOut.Status}");
            }
        }

        public async Task<IEnumerable<StockOutDetailDto>> GetStockOutByProductCodeAsync(string productCode)
        {
            var product = await _unitOfWork.ProductRepository.GetProductByCodeAsync(productCode);
            if (product == null)
                throw new NotFoundExceptions($"Product with code : {productCode} not found");

            var stockOutList = await _unitOfWork.StockOutRepository.GetStockOutByProductCode(productCode);
            if (stockOutList == null)
                throw new NotFoundExceptions($"No stock out records found for product code : {productCode}");

            return _mapper.Map<IEnumerable<StockOutDetailDto>>(stockOutList);

        }
    }
}