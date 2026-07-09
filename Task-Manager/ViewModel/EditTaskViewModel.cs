using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using Task_Manager.Core.Model;
using Task_Manager.Core.Services;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.ViewModel
{
    [QueryProperty(nameof(Task), "Task")]
    public partial class EditTaskViewModel : ObservableObject
    {
        private readonly TaskService _repo;

        private TaskItem originalTask;

        [ObservableProperty]
        private TaskItem taskNew;

        public Array Priorities => Enum.GetValues(typeof(PriorityEnum));

        public EditTaskViewModel(TaskService taskService)
        {
            _repo = taskService;
        }


        public TaskItem Task
        {
            set
            {
                originalTask = value;

                TaskNew = new TaskItem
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
            var result = await _repo.Update(TaskNew);
            if (result.Success)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Błąd", result.ErrorMessage, "OK");
                return;
            }
            //WeakReferenceMessenger.Default.Send(new TaskAddedMessage());

            
        }
    }
}