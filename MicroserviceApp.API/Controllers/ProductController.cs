using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Models;
using MicroserviceApp.Application.Services;
using MicroserviceApp.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace MicroserviceApp.API.Controllers
{
    [Authorize]
    [Microsoft.AspNetCore.Components.Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("product-id/{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return Ok(ApiResponse<ProductDetailDto>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("product-code/{code}")]
        public async Task<IActionResult> GetProductByCode(string code)
        {
            var result = await _productService.GetProductsByCodeAsync(code);
            return Ok(ApiResponse<ProductDetailDto>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetAllProducts([FromQuery]QueryParameters parameters)
        {
            var result = await _productService.GetPageProductAsync(parameters);
            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("product-ctived")]
        public async Task<IActionResult> GetActivedProducts(int page = 1, int pageSize = 0)
        {
            var result = await _productService.GetProductsStatusActivedAsync(page, pageSize);
            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("deactived")]
        public async Task<IActionResult> GetDeactivedProducts(int page = 1, int pageSize = 0)
        {
            var result = await _productService.GetProductsStatusDeActivedAsync(page, pageSize);
            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("stock-low")]
        public async Task<IActionResult> GetProductsStockLow(int page = 1, int pageSize = 0)
        {
            var result = await _productService.ProductsStockLowAsync(page, pageSize);
            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpGet("out-stock")]
        public async Task<IActionResult> GetProductsOutStock(int page = 1, int pageSize = 0)
        {
            var result = await _productService.ProductsOutOfStockAsync(page, pageSize);
            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult("Data berhasil diambil", result));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProduct([FromBody]ProductCreateUpdateDto dto)
        {
            await _productService.AddProductAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil menambahkan product", null));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id,[FromBody] ProductCreateUpdateDto dto)
        {
            await _productService.UpdateProductAsync(id, dto);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil update product",null));
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProductById(Guid id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok(ApiResponse<object>.SuccessResult("Berhasil menghapus product", null));
        }
    }
}