using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ApiTesterApp.Models;
using ApiTesterApp.Services;

namespace ApiTesterApp.ViewModels
{
    internal class AuthViewModel : ViewModelBase
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoginMode = true;
        private User? _authenticatedUser;

        public User? AuthenticatedUser
        {
            get => _authenticatedUser;
            private set => SetProperty(ref _authenticatedUser, value);
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoginMode
        {
            get => _isLoginMode;
            set
            {
                if (SetProperty(ref _isLoginMode, value))
                {
                    OnPropertyChanged(nameof(SwitchModeButtonText));
                    OnPropertyChanged(nameof(SubmitButtonText));
                    ErrorMessage = string.Empty;
                }
            }
        }

        public string SubmitButtonText => IsLoginMode ? "Увійти в систему" : "Зареєструватися";
        public string SwitchModeButtonText => IsLoginMode ? "Немає акаунту? Реєстрація" : "Вже є акаунт? Логін";

        public ICommand SubmitCommand { get; }
        public ICommand SwitchModeCommand { get; }

        public AuthViewModel()
        {
            SubmitCommand = new RelayCommand(_ => OnSubmit());
            SwitchModeCommand = new RelayCommand(_ => IsLoginMode = !IsLoginMode);
        }

        private void OnSubmit()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Будь ласка, заповніть усі поля!";
                return;
            }

            List<User> users = FileService.LoadData<User>("users.json");

            if (IsLoginMode)
            {
                User? existingUser = users.FirstOrDefault(u => u.Login.Equals(Login, StringComparison.OrdinalIgnoreCase));

                if (existingUser != null && PasswordHasher.VerifyPassword(Password, existingUser.PasswordHash))
                {
                    AuthenticatedUser = existingUser;
                }
                else
                {
                    ErrorMessage = "Невірний логін або пароль!";
                }
            }
            else
            {
                if (users.Any(u => u.Login.Equals(Login, StringComparison.OrdinalIgnoreCase)))
                {
                    ErrorMessage = "Користувач з таким логіном вже існує!";
                    return;
                }

                var newUser = new User
                {
                    Login = Login,
                    PasswordHash = PasswordHasher.HashPassword(Password)
                };

                users.Add(newUser);
                FileService.SaveData("users.json", users);

                MessageBox.Show("Реєстрація успішна! Тепер ви можете увійти.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                IsLoginMode = true;
                Password = string.Empty;
            }
        }
    }
}