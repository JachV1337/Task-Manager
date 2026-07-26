using Microsoft.Maui.Storage;

public class TokenService : ITokenService
{
    public Task SaveAsync(string token)
        => SecureStorage.SetAsync("auth_token", token);

    public Task<string?> GetAsync()
        => SecureStorage.GetAsync("auth_token");

    public void Remove()
        => SecureStorage.Remove("auth_token");
}