using System.Net.Http.Json;
using Task_Manager.Core.DTO;

namespace Task_Manager.Infrastructure.Services;

public class AuthApiService
{
    private readonly HttpClient _client;

    public AuthApiService(HttpClient client)
    {
        _client = client;
    }


    public async Task<bool> Register(RegisterDto dto)
    {
        var response = await _client.PostAsJsonAsync(
            "api/auth/register",
            dto);

        return response.IsSuccessStatusCode;
    }

    public async Task<LoginResponseDto?> Login(LoginDto dto)
    {
        var response = await _client.PostAsJsonAsync(
            "api/auth/login",
            dto);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();
    }

    public async Task<LoginResponseDto?> Refresh(string refreshToken)
    {
        var response = await _client.PostAsJsonAsync(
            "api/auth/refresh",
            new RefreshTokenRequestDto { RefreshToken = refreshToken });

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();
    }

    public async Task<bool> Logout(string refreshToken)
    {
        var response = await _client.PostAsJsonAsync(
            "api/auth/logout",
            new RefreshTokenRequestDto { RefreshToken = refreshToken });

        return response.IsSuccessStatusCode;
    }
}
