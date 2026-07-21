using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Services;
using Task_Manager.Core.Services;
using Task_Manager.Infrastructure.Services;

namespace Task_Manager.ViewModel
{
    public partial class MainPageViewModel : ObservableObject
    {
        private readonly AuthService _authService;
        private readonly ITaskApiService _taskApiService;
        [ObservableProperty]
        ObservableCollection<TaskItem> tasks = new();
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteTaskCommand))]
        private bool isBusy;
        [ObservableProperty]
        private string searchBarText = "";
        public String[] Priorities { get; } = { "None", "Low", "Medium", "High" };
        [ObservableProperty]
        public string selectedPriority = "None";
        private CancellationTokenSource _ctsLoading;
        public MainPageViewModel(AuthService authService, ITaskApiService taskApiService)
        {
            _authService = authService;
            _taskApiService = taskApiService;
        
            /*WeakReferenceMessenger.Default.Register<TaskAddedMessage>(this, async (r, m) =>
            {
                await LoadTasks();
            });*/
        }
        [RelayCommand]
        public async Task AddTask()
        {
            await Shell.Current.GoToAsync($"/{nameof(AddTaskPage)}");
        }

        [RelayCommand]
        public async Task LoadTasks()
        {
            _ctsLoading?.Cancel();

            _ctsLoading = new CancellationTokenSource();

            try
            {
                IsBusy = true;

                var tasks = new List<TaskItem>();

                if (string.IsNullOrWhiteSpace(SearchBarText) && SelectedPriority == "None")
                {
                    tasks = await _taskApiService.GetAll();
                }
                else
                {
                    /*await Task.Delay(500, _ctsLoading.Token); // Debounce delay
                     tasks = await _taskApiService.Search(SearchBarText, SelectedPriority, _ctsLoading.Token);
                */}

                Tasks.Clear();

                foreach (var task in tasks)
                {
                    Tasks.Add(task);
                }

            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Pobieranie anulowane");
            }
            finally
            {
                IsBusy = false;
            }
        }

        partial void OnSearchBarTextChanged(string value)
        {
           _ = LoadTasks();
        }

        partial void OnSelectedPriorityChanged(string value)
        {
            _ = LoadTasks();
        }
        public bool CanDeleteTask(TaskItem task)
        {
            return task != null && !IsBusy;
        }
        [RelayCommand(CanExecute = nameof(CanDeleteTask))]
        public async Task DeleteTask(TaskItem task)
        {
            try
            {
                Debug.WriteLine($"Deleting id: {task.id}");
                var result = await _taskApiService.Delete(task.id);
                if (result.Success)
                {
                    Tasks.Remove(task);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się usunąć zadania: {result.ErrorMessage}", "OK");
                }
            }
            catch(Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się usunąć zadania: {ex.Message}", "OK");
            }
            
        }
        [RelayCommand]
        public async Task EditTask(TaskItem task)
        {
            try
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "Task", task }
                };
                await Shell.Current.GoToAsync($"/{nameof(EditTaskPage)}", navigationParameter); ;

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się pobrać zadania: {ex.Message}", "OK");
            }
        }
        [RelayCommand]
        public async Task Logout()
        {
            _authService.Logout();
            await Shell.Current.GoToAsync("///LoginPage");
        }
    }
}
