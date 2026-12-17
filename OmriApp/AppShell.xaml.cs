using OmriApp.ViewModels;
using OmriApp.Views;

namespace OmriApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            BindingContext = new AppShellViewModel();
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
