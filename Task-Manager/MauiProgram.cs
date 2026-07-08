using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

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
            builder.Services.AddSingleton<Services.AuthService>();
            builder.Services.AddTransient<ViewModel.LoginViewModel>();
            builder.Services.AddTransient<ViewModel.MainPageViewModel>();
            builder.Services.AddTransient<ViewModel.AddTaskViewModel>();
            builder.Services.AddTransient<ViewModel.EditTaskViewModel>();
            builder.Services.AddSingleton<Services.TaskDatabase>();
            builder.Services.AddSingleton<Interface.ITaskRepository, Services.TaskRepository>();
            builder.Services.AddSingleton<Services.TaskService>();
            return builder.Build();
        }
    }
}
