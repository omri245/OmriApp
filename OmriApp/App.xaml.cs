using OmriApp.Models;
using OmriApp.Views;

namespace OmriApp
{
    public partial class App : Application
    {
        public AppUser CurrentUser { get; set; }
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new SignInPage());
            var navPage = new NavigationPage(new SignInPage());
            return new Window(navPage);
        }
    }
}