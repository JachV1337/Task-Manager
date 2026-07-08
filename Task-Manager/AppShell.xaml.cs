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
    }
}
