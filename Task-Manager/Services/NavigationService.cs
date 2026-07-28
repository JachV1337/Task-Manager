using Task_Manager;

public class NavigationService : INavigationService
{
    private readonly ITokenService _tokenService;

    public NavigationService(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task LogoutAsync()
    {
        _tokenService.Remove();

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            Application.Current.Windows[0].Page = new AuthShell();
        });
    }
}