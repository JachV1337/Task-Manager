using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FluentValidation;
using Microsoft.VisualBasic;
using System.Diagnostics;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.ViewModel;

[QueryProperty(nameof(Task), "Task")]
public partial class EditTaskViewModel : BaseViewModel<EditTaskViewModel>
{
    private readonly ITaskApiService _taskApiService;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string title = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string description = string.Empty;

    [ObservableProperty]
    private PriorityEnum priority;

    [ObservableProperty]
    private DateTime dueDate;

    [ObservableProperty]
    private bool isCompleted;

    private int taskId;


    public Array Priorities =>
        Enum.GetValues(typeof(PriorityEnum));


    public EditTaskViewModel(ITaskApiService taskApiService,
        IValidator<EditTaskViewModel> validator)
        : base(validator)
    {
        _taskApiService = taskApiService;
        PropertyChanged += (_, e) =>
        {
            Debug.WriteLine($"PropertyChanged: {e.PropertyName}");

            if (e.PropertyName == nameof(IsBusy))
            {
                SaveCommand.NotifyCanExecuteChanged();
            }
        };
    }


    public TaskItem Task
    {
        set
        {
            taskId = value.id;

            Title = value.title;
            Description = value.description;
            Priority = value.priority;
            DueDate = value.dueDate;
            IsCompleted = value.isCompleted;
        }
    }


    [RelayCommand(CanExecute = nameof(CanSaveTask))]
    private async Task Save()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            var dto = new UpdateTaskDto
            {
                id = taskId,
                title = Title,
                description = Description,
                priority = Priority,
                dueDate = DueDate,
                isCompleted = IsCompleted
            };

            Debug.WriteLine(
                $"[EditTaskViewModel.Save] Saving task: {dto.title} (id: {dto.id})");

            var result = await _taskApiService.Update(dto);

            if (result.Success)
            {
                Debug.WriteLine(
                    "[EditTaskViewModel.Save] Update successful");

                WeakReferenceMessenger.Default.Send(
                    new TaskAddedMessage());

                await Shell.Current.GoToAsync("..");
            }
            else
            {
                Debug.WriteLine(
                    $"[EditTaskViewModel.Save] Update failed: {result.ErrorMessage}");

                await Shell.Current.DisplayAlertAsync(
                    "Błąd",
                    result.ErrorMessage,
                    "OK");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }


    private bool CanSaveTask()
    {
        return !IsBusy && IsValid();
    }
}