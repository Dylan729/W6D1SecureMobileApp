namespace W6D1SecureApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell(); // Opens HomePage first
        }
    }
}
