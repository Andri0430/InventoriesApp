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
    public class StockOutController : ControllerBase
    {
        private readonly StockOutService _stockOutService;

        public StockOutController(StockOutService stockOutService)
        {
            _stockOutService = stockOutService;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> GetAllStockOut([FromQuery] QueryParameters parameters)
        {
            var result = await _stockOutService.GetPagedStockOutAsync(parameters);
            return Ok(ApiResponse<PagedResult<StockOutDetailDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetStockOutDetailById(Guid id)
        {
            var result = await _stockOutService.GetDetailStockOutById(id);
            return Ok(ApiResponse<StockOutDetailDto>.SuccessResult($"Berhasil mendapatkan data Stock OUT : {id}", result));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateStockOut(StockOutDto dto)
        {
            await _stockOutService.AddStockOutAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil membuat data Stock Out", null));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateStockOut(Guid id, StockOutDto dto)
        {
            await _stockOutService.UpdateStockOutAsync(id, dto);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil Update data Stock OUT : {id}",null));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateStockOutStatus(Guid id, StockStatus dto)
        {
            await _stockOutService.UpdateStatus(id, dto.ToString());
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil update data Stock Out : {id}", null));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteStockOut(Guid id)
        {
            await _stockOutService.DeleteStockOutAsync(id);
            return Ok(ApiResponse<object>.SuccessResult($"Berhasil hapus data Stock OUT : {id}", null));
        }
    }
}
