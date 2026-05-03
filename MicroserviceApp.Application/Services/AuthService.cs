using MicroserviceApp.Application.DTOs;
using MicroserviceApp.Application.Settings;
using MicroserviceApp.Domain.Entities;
using MicroserviceApp.Domain.Exceptions;
using MicroserviceApp.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using System.Text;

namespace MicroserviceApp.Application.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, IOptions<JwtSettings> jwtSettings, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public string GenerateToken(UserEntity user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddHours(_jwtSettings.ExpireHours),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetUserByEmailAsync(dto.Email);
            if (user != null)
                throw new BadRequestExceptions($"Email {dto.Email} sudah pernah digunakan!");

            var role = await _unitOfWork.RoleRepository.GetRoleByNameAsync(dto.RoleName);
            if (role == null)
                throw new BadRequestExceptions($"Role {dto.RoleName} tidak di temukan!");

            var hashPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var newUser = new Domain.Entities.UserEntity(role.Id, dto.Name, dto.Email, hashPassword);
            await _unitOfWork.UserRepository.AddAsync(newUser);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetUserByEmailAsync(dto.Email);
            if (user == null)
            {
                throw new BadRequestExceptions($"Pengguna {dto.Email} tidak di temukan!");
            }

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isValidPassword)
            {
                _logger.LogWarning("Invalid password attempt for email: {Email}", dto.Email);
                throw new BadRequestExceptions($"Password yang anda masukan salah!");
            }

            var accessToken = GenerateToken(user);

            var refreshToken = GenerateRefreshToken();
            var refreshExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDays);

            user.SetRefreshToken(refreshToken, refreshExpiry);

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangeAsync();

            _logger.LogInformation("User {Email} logged in successfully with role {Role}", dto.Email, user.Role.Name);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Name = user.Name,
                Email = user.Email,
                ExpiredAt = DateTime.Now.AddHours(_jwtSettings.ExpireHours)
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var user = await _unitOfWork.UserRepository.GetUserByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new BadRequestExceptions("Refresh token tidak valid atau sudah expired!");

            var newAccessToken = GenerateToken(user);
            var newRefreshToken = GenerateRefreshToken();
            var newExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDays);

            user.SetRefreshToken(newRefreshToken, newExpiry);
            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangeAsync();

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                Name = user.Name,
                Email = user.Email,
                ExpiredAt = DateTime.UtcNow.AddHours(_jwtSettings.ExpireHours)
            };
        }

        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var user = await _unitOfWork.UserRepository.GetUserByRefreshTokenAsync(refreshToken);
            if (user == null) return;

            user.SetRefreshToken(string.Empty, DateTime.MinValue);
            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangeAsync();

            _logger.LogInformation("User logout: {Email}", user.Email);
        }
    }
}