using W6D1SecureApp.Views;
using W6D1SecureApp.Models;


namespace W6D1SecureApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register navigation routes
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(AccountDetailPage), typeof(AccountDetailPage));
        }
    }
}
