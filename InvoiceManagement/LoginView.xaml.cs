using System;
using System.Windows;
using System.Windows.Controls;

namespace InvoiceManagement
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {

            LoginButton.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Password);
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var passwordEntered = PasswordBox.Password;
            string? envPw = Environment.GetEnvironmentVariable("InvoiceManagement");

            switch (envPw)
            {
                case null:
                    MessageBox.Show("Переменная среды не найдена");
                    break;
                case var pw when pw == passwordEntered:
                    MessageBox.Show("Введён правильный пароль");
                    Window.GetWindow(this).Content = new InvoiceView();
                    break;
                default:
                    MessageBox.Show("Введён неправильный пароль!");
                    break;
            }
        }
    }

    internal class InvoiceView
    {
        public InvoiceView()
        {
        }
    }
}