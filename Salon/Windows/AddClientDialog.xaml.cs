using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using Salon.db;

namespace Salon.Windows
{
    public partial class AddClientDialog : Window
    {
        public AddClientDialog()
        {
            InitializeComponent();
        }

        private bool ValidateData()
        {
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Введите фамилию клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLastName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Введите имя клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите телефон клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            string cleanPhone = Regex.Replace(phone, @"[^\d]", "");
            if (cleanPhone.Length < 10 || cleanPhone.Length > 11)
            {
                MessageBox.Show("Введите корректный номер телефона!\n" +
                    "Пример: +7 (999) 123-45-67 или 89161234567",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(email, emailPattern))
                {
                    MessageBox.Show("Введите корректный email адрес!\n" +
                        "Пример: example@mail.ru",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool CheckDuplicatePhone()
        {
            string phone = txtPhone.Text.Trim();

            var existingClient = Connect.salon.Clients
                .FirstOrDefault(c => c.Phone == phone && c.IsActive == true);

            if (existingClient != null)
            {
                MessageBox.Show($"Клиент с телефоном {phone} уже существует!\n" +
                    $"Имя: {existingClient.LastName} {existingClient.FirstName}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            return false;
        }

        private string FormatPhone(string phone)
        {
            string cleanPhone = Regex.Replace(phone, @"[^\d]", "");

            if (cleanPhone.StartsWith("8") && cleanPhone.Length == 11)
            {
                cleanPhone = "+7" + cleanPhone.Substring(1);
            }
            else if (cleanPhone.StartsWith("7") && cleanPhone.Length == 11)
            {
                cleanPhone = "+" + cleanPhone;
            }
            else if (cleanPhone.Length == 10)
            {
                cleanPhone = "+7" + cleanPhone;
            }

            return cleanPhone;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            if (CheckDuplicatePhone())
                return;

            try
            {
                string lastName = txtLastName.Text.Trim();
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string phone = FormatPhone(txtPhone.Text.Trim());
                string email = txtEmail.Text.Trim();
                string notes = txtNotes.Text.Trim();
                DateTime? birthDate = dpBirthDate.SelectedDate;

                var newClient = new Clients
                {
                    LastName = lastName,
                    FirstName = firstName,
                    MiddleName = string.IsNullOrEmpty(middleName) ? null : middleName,
                    Phone = phone,
                    Email = string.IsNullOrEmpty(email) ? null : email,
                    BirthDate = birthDate,
                    IsActive = true,
                    RegistrationDate = DateTime.Now,
                    TotalVisits = 0,
                    TotalSpent = 0,
                    Notes = string.IsNullOrEmpty(notes) ? null : notes
                };

                Connect.salon.Clients.Add(newClient);
                Connect.salon.SaveChanges();

                MessageBox.Show("Клиент успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}