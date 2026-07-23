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


    public async Task<bool> Login(LoginDto dto)
    {
        var response = await _client.PostAsJsonAsync(
            "api/auth/login",
            dto);

        return response.IsSuccessStatusCode;
    }
}