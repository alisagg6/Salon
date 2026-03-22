using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;
using Salon.Windows;

namespace Salon.Pages
{
    public partial class ClientsPage : Page
    {
        private Clients selectedClient;

        public ClientsPage()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients(string searchText = "")
        {
            try
            {
                var clients = Connect.salon.Clients
                    .Where(c => c.IsActive == true)
                    .OrderBy(c => c.LastName)
                    .ToList();

                if (!string.IsNullOrEmpty(searchText))
                {
                    string search = searchText.ToLower();
                    clients = clients.Where(c =>
                        (c.LastName != null && c.LastName.ToLower().Contains(search)) ||
                        (c.FirstName != null && c.FirstName.ToLower().Contains(search)) ||
                        (c.MiddleName != null && c.MiddleName.ToLower().Contains(search)) ||
                        (c.Phone != null && c.Phone.Contains(search)) ||
                        (c.Email != null && c.Email.ToLower().Contains(search))).ToList();
                }

                ClientsGrid.ItemsSource = clients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var addDialog = new AddClientDialog();
            if (addDialog.ShowDialog() == true)
            {
                LoadClients(SearchBox.Text);
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы действительно хотите удалить клиента:\n" +
                $"{selectedClient.LastName} {selectedClient.FirstName}?\n\n" +
                "Все записи клиента будут также удалены!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var appointments = Connect.salon.Appointments
                        .Where(a => a.ClientID == selectedClient.ClientID)
                        .ToList();

                    foreach (var app in appointments)
                    {
                        var payments = Connect.salon.Payments
                            .Where(p => p.AppointmentID == app.AppointmentID)
                            .ToList();

                        foreach (var payment in payments)
                        {
                            Connect.salon.Payments.Remove(payment);
                        }

                        Connect.salon.Appointments.Remove(app);
                    }

                    Connect.salon.Clients.Remove(selectedClient);
                    Connect.salon.SaveChanges();

                    MessageBox.Show("Клиент успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    selectedClient = null;
                    LoadClients(SearchBox.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления клиента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            LoadClients();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadClients(SearchBox.Text);
        }

        private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientsGrid.SelectedItem != null)
            {
                selectedClient = ClientsGrid.SelectedItem as Clients;
            }
        }
    }
}