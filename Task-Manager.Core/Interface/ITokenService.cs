public interface ITokenService
{
    Task SaveAsync(string accessToken, string refreshToken);
    Task<string?> GetAsync();
    Task<string?> GetRefreshTokenAsync();
    void Remove();
    Task<bool> IsLoggedInAsync();
}
