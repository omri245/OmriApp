using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmriApp.Helpers;
using OmriApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OmriApp.ViewModels
{
    //New SignUp Branch
    public partial class SignUpPageViewModel : ObservableObject
    {
        INavigation _navigation;
        [ObservableProperty]
        private string? _firstName;
        [ObservableProperty]
        private string? _lastName;
        [ObservableProperty]
        private string? _email;
        [ObservableProperty]
        private string? _password;
        [ObservableProperty]
        private string? _mobile;
        [ObservableProperty]
        private bool _entryAsPassword;
        [ObservableProperty]
        private string? _passwordIconCode;
        [ObservableProperty]
        private string? _errorMessage;

        public ICommand? ShowPasswordCommand { get; }

        public SignUpPageViewModel(INavigation navigation)
        {
            _navigation = navigation;
            EntryAsPassword = true;
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
            ShowPasswordCommand = new Command(() =>
            {
                if (EntryAsPassword)
                    PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
                else
                    PasswordIconCode = FontHelper.OPEN_EYE_ICON;
                EntryAsPassword = !EntryAsPassword;
            });
        }

        [RelayCommand]
        private void SignUp()
        {
            try
            {
                //IsBusy = true; //Show lock screen
                //Task.Delay(5000);

                //IsBusy = false;
                ErrorMessage = "GoToMainPage";
            }
            catch (Exception ex)
            {
                //IsBusy = false;
                ErrorMessage = ex.Message;
                //await Shell.Current.DisplayAlert("SignUp",ex.Message, "Cancel");
            }
        }

        [RelayCommand]
        private async Task GoToSignIn()
        {
            await _navigation.PushAsync(new SignInPage());
        }

        private bool Validate()
        {
            return true;
        }
    }
}
