using Task_Manager.Core.Interface;

namespace Task_Manager;

public partial class App : Application
{
    private readonly ITokenService _tokenService;
    private readonly IServiceProvider _serviceProvider;

    public App(
        ITokenService tokenService,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();

        _tokenService = tokenService;
        _serviceProvider = serviceProvider;
    }


    protected override Window CreateWindow(IActivationState? activationState)
    {
        var isLogged = _tokenService.IsLoggedInAsync()
            .GetAwaiter()
            .GetResult();

        if (isLogged)
        {
            return new Window(
                _serviceProvider.GetRequiredService<AppShell>());
        }

        return new Window(
            _serviceProvider.GetRequiredService<AuthShell>());
    }
}