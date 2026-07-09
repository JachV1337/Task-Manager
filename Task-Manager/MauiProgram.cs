using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Task_Manager.Infrastructure.Services;
using Task_Manager.Core.Services;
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
            builder.Services.AddSingleton<TaskDatabase>();
            builder.Services.AddSingleton<Core.Interface.ITaskRepository, TaskRepository>();
            builder.Services.AddSingleton<TaskService>();
            var path = Path.Combine(
            FileSystem.AppDataDirectory,
            "tasks.db");
            builder.Services.AddSingleton(
                new TaskDatabase(path));
            return builder.Build();
        }
    }
}
