using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.DTO;
using Task_Manager.Infrastructure.Services;

namespace Task_Manager.ViewModel
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly AuthApiService _authApiService;
        private readonly ITokenService _tokenService;
        private readonly ISessionService _sessionService;
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string email = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string name = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string password = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string passwordRepeat = "";
        [ObservableProperty]
        string errorMessage = "";
        [ObservableProperty]
        private bool isBusy = false;

        public RegisterViewModel(AuthApiService authApiService, ITokenService tokenService, ISessionService sessionService)
        {
            _authApiService = authApiService;
            _tokenService = tokenService;
            _sessionService = sessionService;
        }
        [RelayCommand]
        public async Task GoToLoginPage()
        {
            if (IsBusy) return;
            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
        }

        [RelayCommand(CanExecute =(nameof(CanRegister)))]
        public async Task Register()
        {
            IsBusy = true;
            try
            {
                RegisterDto registerDto = new RegisterDto()
                {
                    Email = Email,
                    Name = Name,
                    Password = Password
                };
                var response = await _authApiService.Register(registerDto);
                if (!response)
                {
                    ErrorMessage = "Bad credentials check again.";
                }
                else if (response)
                {
                    LoginDto loginDto = new LoginDto()
                    {
                        Email = Email,
                        Password = Password
                    };
                    var responseLogin = await _authApiService.Login(loginDto);
                    if (responseLogin != null)
                    {
                        await _sessionService.LoginAsync(responseLogin.AccessToken, responseLogin.RefreshToken);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }
        public bool CanRegister()
        {
            if (!EmailIsValid())
            {
                return false;
            }
            if (!PasswordIsValid())
            {
                return false;
            }
            if (!NameIsValid())
            {
                return false;
            }
            if(IsBusy)
            {
                return false;
            }
            return true;
        }
        public bool EmailIsValid()
        {
            return Email.Contains("@");
        }
        public bool PasswordIsValid()
        {
            return Password == PasswordRepeat && Password.Length > 7;
        }
        public bool NameIsValid()
        {
            return Name.Length > 2;
        }
    }
}
