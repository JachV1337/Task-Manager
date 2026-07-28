namespace Task_Manager
{
    public partial class AppShell : Shell
    {
        private readonly ITokenService _tokenService;
        public AppShell(ITokenService tokenService)
        {
            _tokenService = tokenService;
            InitializeComponent();
            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("AddTaskPage", typeof(AddTaskPage));
            Routing.RegisterRoute("EditTaskPage", typeof(EditTaskPage));
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (await _tokenService.IsLoggedInAsync())
            {
                await GoToAsync("//MainPage");
            }
            else
            {
                await GoToAsync("//LoginPage");
            }
        }

    }
}
