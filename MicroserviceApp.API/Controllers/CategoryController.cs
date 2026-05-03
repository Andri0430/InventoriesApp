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
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);
            return Ok(ApiResponse<CategoryDto>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> GetAllCategories([FromQuery]QueryParameters parameters)
        {
            var result = await _categoryService.GetPageCategoriesAsync(parameters);
            return Ok(ApiResponse<PagedResult<CategoryDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpPost("create")]
        public async Task<IActionResult> AddCategory(CategoryCreateUpdateDto dto)
        {
            await _categoryService.AddCategoryAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Category berhasil ditambahkan", null));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, CategoryCreateUpdateDto dto)
        {
            await _categoryService.UpdateCateogryAsync(id, dto);

            return Ok(ApiResponse<object>.SuccessResult("Category berhasil diupdate", null));
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return Ok(ApiResponse<object>.SuccessResult("Data berhasil dihapus",null));
        }
    }
}