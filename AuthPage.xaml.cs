using System;
using System.Windows;
using System.Windows.Controls;
using ApiTesterApp.ViewModels;

namespace ApiTesterApp
{
    public partial class AuthPage : Page
    {
        private AuthViewModel _viewModel;

        public AuthPage()
        {
            InitializeComponent();

            _viewModel = new AuthViewModel();
            this.DataContext = _viewModel;

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs? e)
        {
            if (e != null && e.PropertyName == nameof(AuthViewModel.AuthenticatedUser) && _viewModel.AuthenticatedUser != null)
            {
                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.Width = 1000;
                    mainWindow.Height = 700;
                    mainWindow.MinWidth = 900;
                    mainWindow.MinHeight = 600;
                    mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    mainWindow.ResizeMode = ResizeMode.CanResize;

                    mainWindow.MainFrame.Navigate(new MainPage(_viewModel.AuthenticatedUser));
                }
            }
        }
    }
}