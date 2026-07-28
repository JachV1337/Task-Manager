using Microsoft.Maui.Storage;
using System.IdentityModel.Tokens.Jwt;

public class TokenService : ITokenService
{
    public Task SaveAsync(string token)
        => SecureStorage.SetAsync("auth_token", token);

    public Task<string?> GetAsync()
        => SecureStorage.GetAsync("auth_token");

    public void Remove()
        => SecureStorage.Remove("auth_token");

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
                Remove();
                return false;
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