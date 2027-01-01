using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FluentValidation;
using FluentValidation.Results;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Interface;
using Task_Manager.Validator;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.ViewModel
{
    public partial class AddTaskViewModel : BaseViewModel<AddTaskViewModel>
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
        [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
        private string taskDescription = "";
        [ObservableProperty]
        private PriorityEnum selectedPriority;
        [ObservableProperty]
        private DateTime selectedDate = DateTime.Now;
        public Array Priorities => Enum.GetValues(typeof(PriorityEnum));

        public AddTaskViewModel(
        ITaskApiService taskApiService,
        IValidator<AddTaskViewModel> validator)
        : base(validator)
        {
            _taskApiService = taskApiService;
            PropertyChanged += (_, e) =>
            {
                Debug.WriteLine($"PropertyChanged: {e.PropertyName}");

                if (e.PropertyName == nameof(IsBusy))
                {
                    SaveTaskCommand.NotifyCanExecuteChanged();
                }
            };
        }
        [RelayCommand(CanExecute = nameof(CanAddTask))]
        public async Task SaveTask()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                Debug.WriteLine($"Adding task: {TaskTitle}");

                if (!await ValidateAsync())
                    return;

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
                    WeakReferenceMessenger.Default.Send(new TaskAddedMessage());
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Błąd",
                        result.ErrorMessage,
                        "OK");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"SaveTask error: {ex}");
                await Shell.Current.DisplayAlertAsync(
                    "Błąd", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
        private bool CanAddTask()
        {
            return !IsBusy && IsValid();
        }
    }
}
