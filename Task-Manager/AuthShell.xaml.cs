namespace Task_Manager;

public partial class AuthShell : Shell
{
    public AuthShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
    }
}