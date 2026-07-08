using Task_Manager.ViewModel;

namespace Task_Manager;

public partial class EditTaskPage : ContentPage
{
	public EditTaskPage(EditTaskViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}