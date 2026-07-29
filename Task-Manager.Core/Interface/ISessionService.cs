public interface ISessionService
{
    Task LoginAsync(string token);
    Task LogoutAsync();
    Task<bool> IsLoggedInAsync();
}