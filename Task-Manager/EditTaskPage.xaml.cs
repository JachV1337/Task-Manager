using Task_Manager.ViewModel;

namespace Task_Manager;

public partial class EditTaskPage : ContentPage
{
	public EditTaskPage(EditTaskViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
    private async void OnFieldUnfocused(object sender, FocusEventArgs e)
    {
        if (sender is Entry entry &&
            BindingContext is EditTaskViewModel vm)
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