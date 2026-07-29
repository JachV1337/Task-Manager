using Task_Manager;

public class NavigationService : INavigationService
{
    private readonly ITokenService _tokenService;
    private readonly ISessionService _sessionService;

    public NavigationService(ITokenService tokenService,ISessionService sessionService)
    {
        _tokenService = tokenService;
        _sessionService = sessionService;
    }

    public async Task LogoutAsync()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await _sessionService.LogoutAsync();   
        });
    }
}