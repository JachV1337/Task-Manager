using Microsoft.Extensions.DependencyInjection;
using Task_Manager.Core.Interface;
using Task_Manager;


public class SessionService : ISessionService
{
    private readonly ITokenService _tokenService;
    private readonly IServiceProvider _serviceProvider;

    public SessionService(
        ITokenService tokenService,
        IServiceProvider serviceProvider)
    {
        _tokenService = tokenService;
        _serviceProvider = serviceProvider;
    }
    public async Task LoginAsync(string token)
    {
        // zapisujemy JWT
        await _tokenService.SaveAsync(token);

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
        // usuwamy JWT
        _tokenService.Remove();

        // pobieramy AuthShell z kontenera
        var authShell = _serviceProvider.GetRequiredService<AuthShell>();

        // pokazujemy ekran logowania
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = authShell;
        }

        await Task.CompletedTask;
    }

    public async Task<bool> IsLoggedInAsync()
    {
        return await _tokenService.IsLoggedInAsync();
    }
}
