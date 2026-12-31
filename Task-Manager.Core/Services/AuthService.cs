using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;
using BCrypt.Net;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
namespace Task_Manager.Core.Services
{
    public class AuthService
    {
        private readonly JwtService _jwtService;
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public AuthService(IUserRepository userRepository, JwtService jwtService, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this email already exists.");
            }
            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hash,
                RoleId = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _userRepository.AddAsync(user, CancellationToken.None);
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

            if (existingUser == null)
            {
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(
                dto.Password,
                existingUser.PasswordHash))
            {
                return null;
            }

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = existingUser.Id,
                Token = _jwtService.GenerateRefreshToken(),
                ExpiresOnUtc = DateTime.UtcNow.AddDays(7)
            };

            await _refreshTokenRepository.SaveRefreshToken(refreshToken);

            var accesToken = _jwtService.GenerateToken(existingUser);

            return new LoginResponseDto
            {
                AccesToken = accesToken,
                RefreshToken = refreshToken.Token
            };
        }
    }
}
