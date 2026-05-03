using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Models;
using MicroserviceApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            await _authService.RegisterAsync(dto);
            return Ok(ApiResponse<object>.SuccessResult("Register Berhasil!", null));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Ok(ApiResponse<object>.SuccessResult("Login Berhasil", 
                   new { result.AccessToken, result.Name, result.Email, result.ExpiredAt }
            ));
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return BadRequest(new { message = "Refresh token tidak ditemukan!" });
            var result = await _authService.RefreshTokenAsync(refreshToken);

            Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Ok(ApiResponse<object>.SuccessResult("Refresh Token Berhasil",
                     new { result.AccessToken, result.Name, result.Email, result.ExpiredAt }
                ));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return BadRequest(new { message = "Refresh token tidak ditemukan!" });
            await _authService.RevokeRefreshTokenAsync(refreshToken);
            Response.Cookies.Delete("refreshToken");
            
            return Ok(ApiResponse<object>.SuccessResult("Berhasil Logout", null));
        }
    }
}