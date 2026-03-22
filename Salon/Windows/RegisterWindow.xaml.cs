using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using Salon.db;

namespace Salon.Windows
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private bool ValidateData()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;
            string email = txtEmail.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return false;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Логин должен быть не менее 3 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return false;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return false;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Введите email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Некорректный email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Введите фамилию и имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите телефон!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private int GetClientRoleId()
        {
            var clientRole = Connect.salon.Roles.FirstOrDefault(r => r.RoleName == "Клиент");

            if (clientRole == null)
            {
                var newRole = new Roles
                {
                    RoleName = "Клиент",
                    Description = "Зарегистрированный клиент салона"
                };
                Connect.salon.Roles.Add(newRole);
                Connect.salon.SaveChanges();

                return newRole.RoleID;
            }

            return clientRole.RoleID;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string email = txtEmail.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            try
            {
                var existingUser = Connect.salon.Users
                    .FirstOrDefault(u => u.Username == username || u.Email == email);

                if (existingUser != null)
                {
                    MessageBox.Show("Пользователь с таким логином или email уже существует!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int clientRoleId = GetClientRoleId();

                var newUser = new Users
                {
                    Username = username,
                    PasswordHash = password,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Phone = phone,
                    RoleID = clientRoleId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                Connect.salon.Users.Add(newUser);
                Connect.salon.SaveChanges();

                var newClient = new Clients
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Phone = phone,
                    Email = email,
                    IsActive = true,
                    RegistrationDate = DateTime.Now,
                    TotalVisits = 0,
                    TotalSpent = 0,
                    Notes = null
                };

                Connect.salon.Clients.Add(newClient);
                Connect.salon.SaveChanges();

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}