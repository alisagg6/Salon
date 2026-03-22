using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;

namespace Salon.Windows
{
    public partial class AddAppointmentDialog : Window
    {
        public AddAppointmentDialog()
        {
            InitializeComponent();
            LoadClients();
            LoadMasters();
            LoadServices();
            LoadStatuses();
            dpDate.SelectedDate = DateTime.Today;
        }

        private void LoadClients()
        {
            try
            {
                var clients = Connect.salon.Clients
                    .Where(c => c.IsActive == true)
                    .OrderBy(c => c.LastName)
                    .ToList()
                    .Select(c => new { c.ClientID, FullName = c.LastName + " " + c.FirstName + (string.IsNullOrEmpty(c.MiddleName) ? "" : " " + c.MiddleName) })
                    .ToList();

                cmbClient.ItemsSource = clients;
                if (cmbClient.Items.Count > 0) cmbClient.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadMasters()
        {
            try
            {
                var masters = Connect.salon.Users
                    .Where(u => (u.RoleID == 2 || u.RoleID == 3) && u.IsActive == true)
                    .ToList()
                    .Select(u => new { u.UserID, FullName = u.LastName + " " + u.FirstName })
                    .OrderBy(u => u.FullName)
                    .ToList();

                cmbMaster.ItemsSource = masters;
                if (cmbMaster.Items.Count > 0) cmbMaster.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки мастеров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadServices()
        {
            try
            {
                var services = Connect.salon.Services
                    .Where(s => s.IsActive == true)
                    .OrderBy(s => s.ServiceName)
                    .ToList();

                cmbService.ItemsSource = services;
                if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatuses()
        {
            try
            {
                var statuses = Connect.salon.AppointmentStatuses.ToList();
                cmbStatus.ItemsSource = statuses;
                if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Service_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbService.SelectedItem != null)
            {
                dynamic selectedService = cmbService.SelectedItem;
                txtDuration.Text = $"{selectedService.DurationMinutes} мин";
                txtPrice.Text = $"{selectedService.Price:N0} руб.";
            }
        }

        private bool ValidateData()
        {
            if (cmbClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbMaster.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbService.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtStartTime.Text))
            {
                MessageBox.Show("Введите время начала!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            TimeSpan startTime;
            if (!TimeSpan.TryParse(txtStartTime.Text, out startTime))
            {
                MessageBox.Show("Неверный формат времени!\nИспользуйте формат: 09:00 или 14:30",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                dynamic service = cmbService.SelectedItem;
                int duration = service.DurationMinutes;

                TimeSpan startTime = TimeSpan.Parse(txtStartTime.Text);
                TimeSpan endTime = startTime.Add(TimeSpan.FromMinutes(duration));

                if (endTime.TotalHours > 23.5)
                {
                    MessageBox.Show("Время окончания не может быть позже 23:59!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newAppointment = new Appointments
                {
                    ClientID = (int)cmbClient.SelectedValue,
                    UserID = (int)cmbMaster.SelectedValue,
                    ServiceID = (int)cmbService.SelectedValue,
                    AppointmentDate = dpDate.SelectedDate.Value,
                    StartTime = startTime,
                    EndTime = endTime,
                    StatusID = (int)cmbStatus.SelectedValue,
                    Notes = txtNotes.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                Connect.salon.Appointments.Add(newAppointment);
                Connect.salon.SaveChanges();

                MessageBox.Show("Запись успешно создана!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания записи: {ex.Message}", "Ошибка",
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