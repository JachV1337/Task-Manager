using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Task_Manager.Services;

namespace Task_Manager.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string email = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string password = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private bool isBusy;

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
        }

        public bool CanLogin()
        {
            return !IsBusy && !string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password) && Email.Contains("@");
        }
        [RelayCommand(CanExecute = nameof(CanLogin))]
        public async Task Login()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                var isLoggedIn = await _authService.LoginAsync(Email, Password);

                if (isLoggedIn)
                {
                    await Shell.Current.GoToAsync($"/{nameof(MainPage)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
