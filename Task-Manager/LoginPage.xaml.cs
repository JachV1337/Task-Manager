using System.Security.Cryptography.X509Certificates;
using Task_Manager.ViewModel;

namespace Task_Manager;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel loginViewModel)
	{
		InitializeComponent();
        BindingContext = loginViewModel;
    }
}