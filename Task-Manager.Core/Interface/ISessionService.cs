public interface ISessionService
{
    Task LoginAsync(string accessToken, string refreshToken);
    Task LogoutAsync();
    Task<bool> IsLoggedInAsync();
}