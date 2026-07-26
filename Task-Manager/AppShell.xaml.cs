namespace Task_Manager
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("AddTaskPage", typeof(AddTaskPage));
            Routing.RegisterRoute("EditTaskPage", typeof(EditTaskPage));
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var token = await SecureStorage.GetAsync("auth_token");

            if (!string.IsNullOrEmpty(token))
            {
                await GoToAsync("//MainPage");
            }
        }
    }
}
