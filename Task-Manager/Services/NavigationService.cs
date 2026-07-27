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
            await Shell.Current.GoToAsync("//LoginPage");
        });
    }
}