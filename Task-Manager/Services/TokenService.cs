using Microsoft.Maui.Storage;
using System.IdentityModel.Tokens.Jwt;

public class TokenService : ITokenService
{
    public async Task SaveAsync(string accessToken, string refreshToken)
    {
        await SecureStorage.SetAsync("auth_token", accessToken);
        await SecureStorage.SetAsync("refresh_token", refreshToken);
    }

    public Task<string?> GetAsync()
        => SecureStorage.GetAsync("auth_token");

    public Task<string?> GetRefreshTokenAsync()
        => SecureStorage.GetAsync("refresh_token");

    public void Remove()
    {
        SecureStorage.Remove("auth_token");
        SecureStorage.Remove("refresh_token");
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var token = await GetAsync();

        if (string.IsNullOrWhiteSpace(token))
            return false;


        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
        {
            Remove();
            return false;
        }


        try
        {
            var jwt = handler.ReadJwtToken(token);

            if (jwt.ValidTo <= DateTime.UtcNow)
            {
                return !string.IsNullOrWhiteSpace(await GetRefreshTokenAsync());
            }

            return true;
        }
        catch
        {
            Remove();
            return false;
        }
    }
}