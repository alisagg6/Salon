using System;
using System.Linq;
using System.Windows;
using Salon.db;

namespace Salon.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var user = Connect.salon.Users
                    .FirstOrDefault(u => u.Username == username &&
                                         u.PasswordHash == password &&
                                         u.IsActive == true);

                if (user != null)
                {
                    App.CurrentUserId = user.UserID;
                    App.CurrentUserName = user.Username;
                    App.CurrentUserFullName = $"{user.LastName} {user.FirstName}";

                    var role = Connect.salon.Roles.FirstOrDefault(r => r.RoleID == user.RoleID);
                    App.CurrentUserRole = role?.RoleName ?? "";

                    if (App.CurrentUserRole == "Администратор")
                    {
                        var adminWindow = new AdminWindow();
                        adminWindow.Show();
                        this.Close();
                    }
                    else if (App.CurrentUserRole == "Мастер" || App.CurrentUserRole == "Старший мастер")
                    {
                        var masterWindow = new MasterWindow();
                        masterWindow.Show();
                        this.Close();
                    }
                    else if (App.CurrentUserRole == "Клиент")
                    {
                        var clientWindow = new ClientWindow();
                        clientWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show($"Неизвестная роль пользователя: {App.CurrentUserRole}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
}