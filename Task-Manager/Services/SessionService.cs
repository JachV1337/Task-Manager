using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Task_Manager.Core.Interface;
using Task_Manager.Infrastructure.Services;
using Task_Manager;


public class SessionService : ISessionService
{
    private readonly ITokenService _tokenService;
    private readonly IServiceProvider _serviceProvider;
    private readonly AuthApiService _authApiService;
    private readonly ILogger<SessionService> _logger;

    public SessionService(
        ITokenService tokenService,
        IServiceProvider serviceProvider,
        AuthApiService authApiService,
        ILogger<SessionService> logger)
    {
        _tokenService = tokenService;
        _serviceProvider = serviceProvider;
        _authApiService = authApiService;
        _logger = logger;
    }
    public async Task LoginAsync(string accessToken, string refreshToken)
    {
        // Zapisujemy oba tokeny w bezpiecznym magazynie.
        await _tokenService.SaveAsync(accessToken, refreshToken);

        // pobieramy AppShell z kontenera DI
        var appShell = _serviceProvider.GetRequiredService<AppShell>();

        // zmieniamy cały "root" aplikacji
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = appShell;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            var refreshToken = await _tokenService.GetRefreshTokenAsync();
            if (!string.IsNullOrWhiteSpace(refreshToken)
                && !await _authApiService.Logout(refreshToken))
            {
                _logger.LogWarning("The server did not revoke the refresh token during logout.");
            }
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Could not reach the server to revoke the refresh token during logout.");
        }
        finally
        {
            _tokenService.Remove();

            var authShell = _serviceProvider.GetRequiredService<AuthShell>();
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = authShell;
            }
        }
    }

    public async Task<bool> IsLoggedInAsync()
    {
        return await _tokenService.IsLoggedInAsync();
    }
}
