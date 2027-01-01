using Task_Manager.ViewModel;

namespace Task_Manager;

public partial class AddTaskPage : ContentPage
{
	public AddTaskPage(AddTaskViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
    private async void OnFieldUnfocused(object sender, FocusEventArgs e)
    {
        if (sender is Entry entry &&
            BindingContext is AddTaskViewModel vm)
        {
            var propertyName =
                SemanticProperties.GetDescription(entry);

            if (!string.IsNullOrEmpty(propertyName))
            {
                await vm.ValidateFieldAsync(propertyName);
            }
        }
    }
}