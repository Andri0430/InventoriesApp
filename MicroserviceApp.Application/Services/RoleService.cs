using AutoMapper;
using FluentValidation;
using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Helpers;
using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Exceptions;
using MicroserviceApp.Domain.Interfaces;

namespace MicroserviceApp.Application.Services
{
    public class RoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<RoleCreateUpdateDto> _validator;
        private readonly CacheService _cacheService;
        private const string cacheKeyPage = "roles:Page";

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<RoleCreateUpdateDto> validator, CacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _cacheService = cacheService;
        }

        public async Task<PagedResult<RoleDto>> GetPageRolesAsync(QueryParameters parameters)
        {
            var cacheKey = $"roles:paged:page={parameters.Page}:size={parameters.PageSize}:search={parameters.Search}:sortBy={parameters.SortBy}:sortDir={parameters.SortDirection}";
            var cached = await _cacheService.GetAllAsync<PagedResult<RoleDto>>(cacheKey);
            if (cached != null) return cached;

            var (data, totalData) = await _unitOfWork.RoleRepository.GetPagedRoleAsync(parameters);
            if(data == null || !data.Any()) 
                throw new NotFoundExceptions("No roles found");

            var mappedDate = _mapper.Map<IEnumerable<RoleDto>>(data);
            var totalPages = (int)Math.Ceiling((double)totalData / parameters.PageSize);

            var result = new PagedResult<RoleDto>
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

        public async Task<RoleDto> GetRoleByIdAsync(Guid id)
        {
            var role = await _unitOfWork.RoleRepository.GetByIdAsync(id);
            if (role == null) throw new NotFoundExceptions($"Role with id : {id} not found");
            return _mapper.Map<RoleDto>(role);
        }

        public async Task AddRoleAsync(RoleCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingRole = await _unitOfWork.RoleRepository.GetRoleByNameAsync(dto.Name);
            if (existingRole != null) throw new BadRequestExceptions($"Role with name : {dto.Name} already exists");

            var createRole = new Domain.Entities.RoleEntity(dto.Name);

            await _unitOfWork.RoleRepository.AddAsync(createRole);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task UpdateRoleAsync(Guid id, RoleCreateUpdateDto dto)
        {
            await ValidationHelper.ValidateAsync(_validator, dto);

            var existingRole = await _unitOfWork.RoleRepository.GetByIdAsync(id);
            if (existingRole == null)
                throw new NotFoundExceptions($"Role with Id : {id} not found");

            if (existingRole.Name != existingRole.Name)
            {
                var getRoleByName = await _unitOfWork.RoleRepository.GetRoleByNameAsync(dto.Name);
                if (getRoleByName != null)
                    throw new BadRequestExceptions($"Role with name : {dto.Name} already exists");
            }

            existingRole.Update(dto.Name);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);
        }

        public async Task DeleteRoleAsync(Guid id)
        {
            var existingRole = await _unitOfWork.RoleRepository.GetByIdAsync(id);
            if (existingRole == null) throw new NotFoundExceptions($"Role with id : {id} not found");
            _unitOfWork.RoleRepository.Delete(existingRole);
            await _unitOfWork.SaveChangeAsync();
            await _cacheService.RemoveByPrefixAsync(cacheKeyPage);

        }
    }
}