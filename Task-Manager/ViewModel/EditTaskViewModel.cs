using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Core.Services;
using Task_Manager.Infrastructure.Services;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.ViewModel
{
    [QueryProperty(nameof(Task), "Task")]
    public partial class EditTaskViewModel : ObservableObject
    {
        private readonly ITaskApiService _taskApiService;


        [ObservableProperty]
        private UpdateTaskDto? taskNew;

        public Array Priorities => Enum.GetValues(typeof(PriorityEnum));

        public EditTaskViewModel(ITaskApiService taskApiService)
        {
            _taskApiService = taskApiService;
        }


        public TaskItem Task
        {
            set
            {
                TaskNew = new UpdateTaskDto
                {
                    id = value.id,
                    title = value.title,
                    description = value.description,
                    priority = value.priority,
                    dueDate = value.dueDate,
                    isCompleted = value.isCompleted
                };
            }
        }


        [RelayCommand]
         public async Task Save()
         {
            if (TaskNew is not null)
            {
                Debug.WriteLine($"[EditTaskViewModel.Save] Saving task: {TaskNew.title} (id: {TaskNew.id})");
                var result = await _taskApiService.Update(TaskNew);
                if (result.Success)
                {
                    Debug.WriteLine("[EditTaskViewModel.Save] Update successful, sending message");
                    WeakReferenceMessenger.Default.Send(new TaskAddedMessage());
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    Debug.WriteLine($"[EditTaskViewModel.Save] Update failed: {result.ErrorMessage}");
                    await Shell.Current.DisplayAlertAsync("Błąd", result.ErrorMessage, "OK");
                    return;
                }
            }

         }
    }
}