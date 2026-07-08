using Task_Manager.ViewModel;

namespace Task_Manager
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is MainPageViewModel vm)
            {
                vm.LoadTasksCommand.Execute(null);
            }
        }
    }
}
