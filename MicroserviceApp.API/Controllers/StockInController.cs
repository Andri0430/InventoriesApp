using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Models;
using MicroserviceApp.Application.Services;
using MicroserviceApp.Domain.Common;
using MicroserviceApp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceApp.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StockInController : ControllerBase
    {
        private readonly StockInService _stockInService;
        public StockInController(StockInService stockInService)
        {
            _stockInService = stockInService;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> GetAllStockIn([FromQuery] QueryParameters parameters)
        {
            var result = await _stockInService.GetPagedStockInAsync(parameters);
            return Ok(ApiResponse<PagedResult<StockInDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetailStockIn(Guid id)
        {
            var result = await _stockInService.GetDetailStockIn(id);
            return Ok(ApiResponse<StockInDto>.SuccessResult($"Berhasil mendapatkan data Stock IN", result));
        }

        [HttpPost("create")]
        public async Task<IActionResult> AddStockIn(StockInCreateUpdateDto dto)
        {
            await _stockInService.AddStockInAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil membuat Stock IN", null));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateStockIn(Guid id, StockInCreateUpdateDto dto)
        {
            await _stockInService.UpdateStockInAsync(id, dto);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil update Stock IN : {id}", null));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateStockInStatus(Guid id, StockStatus dto)
        {
            await _stockInService.UpdateStatus(id, dto.ToString());
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil Update Status Stok IN : ${id}",null));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteStockIn(Guid id)
        {
            await _stockInService.DeleteStockInAsync(id);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil menghapus data Stock IN {id}", null));
        }
    }
}
