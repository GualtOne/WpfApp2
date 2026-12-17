using System;
using System.Windows;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Views
{
    public partial class LoginWindow : Window
    {
        public User CurrentUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pwd = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Введите логин и пароль.", "Вход",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var user = DatabaseHelper.Authenticate(login, pwd);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Вход",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                CurrentUser = user;
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser = null; // гость
            DialogResult = true;
        }
    }
}