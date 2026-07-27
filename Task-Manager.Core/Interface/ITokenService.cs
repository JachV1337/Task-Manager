public interface ITokenService
{
    Task SaveAsync(string token);
    Task<string?> GetAsync();
    void Remove();
    Task<bool> IsLoggedInAsync();
}