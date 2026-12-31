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

            var rawRefreshToken = _jwtService.GenerateRefreshToken();
            var refreshToken = CreateRefreshToken(existingUser.Id, rawRefreshToken);
            await _refreshTokenRepository.SaveRefreshTokenAsync(refreshToken);

            return CreateLoginResponse(existingUser, rawRefreshToken);
        }

        public async Task<LoginResponseDto?> RefreshAsync(RefreshTokenRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                return null;
            }

            var nowUtc = DateTime.UtcNow;
            var currentToken = await _refreshTokenRepository.GetByTokenAsync(
                _jwtService.HashRefreshToken(dto.RefreshToken));

            if (currentToken == null
                || currentToken.RevokedOnUtc != null
                || currentToken.ExpiresOnUtc <= nowUtc)
            {
                return null;
            }

            var user = await _userRepository.GetByIdAsync(currentToken.UserId);
            if (user == null)
            {
                return null;
            }

            var rawRefreshToken = _jwtService.GenerateRefreshToken();
            var replacement = CreateRefreshToken(user.Id, rawRefreshToken);
            var rotated = await _refreshTokenRepository.RotateRefreshTokenAsync(
                currentToken.Id,
                replacement,
                nowUtc);

            return rotated ? CreateLoginResponse(user, rawRefreshToken) : null;
        }

        public async Task LogoutAsync(RefreshTokenRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                return;
            }

            await _refreshTokenRepository.RevokeRefreshTokenAsync(
                _jwtService.HashRefreshToken(dto.RefreshToken),
                DateTime.UtcNow);
        }

        private RefreshToken CreateRefreshToken(int userId, string rawToken)
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Token = _jwtService.HashRefreshToken(rawToken),
                ExpiresOnUtc = DateTime.UtcNow.AddDays(7)
            };
        }

        private LoginResponseDto CreateLoginResponse(User user, string rawRefreshToken)
        {
            return new LoginResponseDto
            {
                AccessToken = _jwtService.GenerateToken(user),
                RefreshToken = rawRefreshToken
            };
        }
    }
}
