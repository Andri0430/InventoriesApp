using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Models;
using MicroserviceApp.Application.Services;
using MicroserviceApp.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceApp.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly SupplierService _supplierService;
        public SupplierController(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetSupplierById(Guid id)
        {
            var result = await _supplierService.GetSupplierByIdAsync(id);
            return Ok(ApiResponse<SupplierDto>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> GetSuppliers([FromQuery]QueryParameters parameters)
        {
            var result = await _supplierService.GetPagedSupplierAsync(parameters);
            return Ok(ApiResponse<PagedResult<SupplierDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpPost("create")]
        public async Task<IActionResult> AddSupplier(SupplierCreateUpdateDto dto)
        {
            await _supplierService.AddSupplierAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("berhasil tambah supplier", null));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateSupplier(Guid id, SupplierCreateUpdateDto dto)
        {
            await _supplierService.UpdateSupplierAsync(id, dto);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil Update Supplier ID : {id}", null));
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteSupplier(Guid id)
        {
            await _supplierService.DeleteSupplierAsync(id);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil Hapus Supplier ID : {id}", null));
        }
    }
}