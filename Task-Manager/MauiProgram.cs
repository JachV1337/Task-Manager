using CommunityToolkit.Maui;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Services;
using Task_Manager.Infrastructure.Services;
using Task_Manager.Services;
using Task_Manager.Validator;
namespace Task_Manager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            string UriLocal = "http://localhost:5087";
            string UriServer = "https://task-manager-kw91.onrender.com/";
            builder.Services.AddSingleton<IUserRepository, UserRepository>();
            builder.Services.AddHttpClient<ITaskApiService, TaskApiService>(client =>
            {
                client.BaseAddress = new Uri(UriLocal);
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
            builder.Services.AddHttpClient<AuthApiService>(client =>
            {
                client.BaseAddress = new Uri(UriLocal);
            });
            builder.Services.AddValidatorsFromAssemblyContaining<AddTaskViewModelValidator>(ServiceLifetime.Transient);
            builder.Services.AddValidatorsFromAssemblyContaining<EditTaskViewModelValidator>(ServiceLifetime.Transient);
            builder.Services.AddTransient<AuthHeaderHandler>();
             builder.Services.AddSingleton<ViewModel.MainPageViewModel>();
             builder.Services.AddTransient<ViewModel.LoginViewModel>();
             builder.Services.AddTransient<ViewModel.AddTaskViewModel>();
             builder.Services.AddTransient<ViewModel.EditTaskViewModel>();
            builder.Services.AddTransient<ViewModel.RegisterViewModel>();
            builder.Services.AddSingleton<ITokenService, TokenService>();
            builder.Services.AddSingleton<ISessionService, SessionService>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<AuthShell>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();

            /*var path = Path.Combine(
                FileSystem.AppDataDirectory,
                "tasks.db");

            builder.Services.AddSingleton<TaskDatabase>(
                new TaskDatabase(path));*/

            builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
            builder.Services.AddSingleton<TaskService>();
            return builder.Build();
        }
    }
}
