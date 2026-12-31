using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Services;
using Task_Manager.Infrastructure.Services;

namespace Task_Manager.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthApiService _authApi;
        private readonly ITokenService _tokenService;
        private readonly ISessionService _sessionService;
        
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string email = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string password = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private bool isBusy;

        public LoginViewModel(AuthApiService authApi, ITokenService tokenService,ISessionService sessionService)
        {
            _authApi = authApi;
            _tokenService = tokenService;
            _sessionService = sessionService;
        }

        [RelayCommand]
        public async Task GoToRegisterPage()
        {
            if (IsBusy) return;
            await Shell.Current.GoToAsync($"/{nameof(RegisterPage)}");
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

                var result = await _authApi.Login(new LoginDto
                {
                    Email = Email,
                    Password = Password
                });

                if (result != null)
                {
                    await _sessionService.LoginAsync(result.AccessToken, result.RefreshToken);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
