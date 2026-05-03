using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Models;
using MicroserviceApp.Application.Services;
using MicroserviceApp.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceApp.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleService _roleService;

        public RoleController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetRoleById(Guid id)
        {
            var result = await _roleService.GetRoleByIdAsync(id);
            return Ok(ApiResponse<RoleDto>.SuccessResult("Berhasil mendapatkan data", result));
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> GetAllRole([FromQuery]QueryParameters parameters)
        {
            var result = await _roleService.GetPageRolesAsync(parameters);

            return Ok(ApiResponse<PagedResult<RoleDto>>.SuccessResult("Berhasil mendapatkan data", result));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public async Task<IActionResult> AddRole(RoleCreateUpdateDto dto)
        {
            await _roleService.AddRoleAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil menambahkan Role",null));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateRole(Guid id,RoleCreateUpdateDto dto)
        {
            await _roleService.UpdateRoleAsync(id,dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil update Role", null));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            await _roleService.DeleteRoleAsync(id);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil menghapus Role", null));
        }
    }
}