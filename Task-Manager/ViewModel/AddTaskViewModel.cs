using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Layouts;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.Model;
using Task_Manager.Core.Services;
using Task_Manager.Core.Services;
using static Task_Manager.Core.Model.TaskItem;
using Task_Manager.Infrastructure.Services;
using Task_Manager.Core.Interface;
using Task_Manager.Core.DTO;

namespace Task_Manager.ViewModel
{
    public partial class AddTaskViewModel : ObservableObject
    {
        public readonly ITaskApiService _taskApiService;
        [ObservableProperty]
        private DateTime minimumDate = DateTime.Now;
        [ObservableProperty]
        private DateTime maximumDate = DateTime.Now.AddYears(1);
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
        private string taskTitle = "";
        [ObservableProperty]
        private string taskDescription = "";
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
        private PriorityEnum selectedPriority;
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
        private DateTime selectedDate = DateTime.Now;
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
        private bool isBusy;
        public Array Priorities => Enum.GetValues(typeof(PriorityEnum));

        public AddTaskViewModel(ITaskApiService taskApiService) {
            _taskApiService = taskApiService;
        }
        [RelayCommand(CanExecute = nameof(CanSaveTask))]
         public async Task SaveTask()
         {
             if (IsBusy)
                 return;
             IsBusy = true;
             Debug.WriteLine($"[AddTaskViewModel.SaveTask] Adding task: {TaskTitle}");
             var newTask = new CreateTaskDto
             {
                 title = TaskTitle,
                 description = TaskDescription,
                 priority = SelectedPriority,
                 dueDate = SelectedDate
             };
             var result = await _taskApiService.Add(newTask);
             if (result.Success)
             {
                 Debug.WriteLine("[AddTaskViewModel.SaveTask] Add successful, sending message");
                 WeakReferenceMessenger.Default.Send(new TaskAddedMessage());
                 // Here you would typically call a service to add the task to a database or API
                 // For demonstration purposes, we'll just simulate a delay
                 await Task.Delay(500);
                 // After adding the task, navigate back to the main page
                 await Shell.Current.GoToAsync("..");

             }
             else
             {
                 Debug.WriteLine($"[AddTaskViewModel.SaveTask] Add failed: {result.ErrorMessage}");
                 await Shell.Current.DisplayAlertAsync("Błąd",result.ErrorMessage,"OK");
                 return;
             }
             IsBusy = false;
         }
        public bool CanSaveTask()
        {
            return !string.IsNullOrWhiteSpace(TaskTitle) && TaskTitle.Length > 3 && !IsBusy;
        }
    }
}
