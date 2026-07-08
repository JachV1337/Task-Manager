using Task_Manager.ViewModel;

namespace Task_Manager;

public partial class AddTaskPage : ContentPage
{
	public AddTaskPage(AddTaskViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}