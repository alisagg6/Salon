using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Salon.db;
using Salon.Windows;

namespace Salon.Pages
{
    public partial class ClientAppointmentsPage : Page
    {
        private int clientId;

        public ClientAppointmentsPage()
        {
            InitializeComponent();
            LoadClientId();
            LoadStatuses();
            LoadAppointments();
        }

        private void LoadClientId()
        {
            try
            {
                var user = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                if (user != null)
                {
                    var client = Connect.salon.Clients
                        .FirstOrDefault(c => c.Email == user.Email || c.Phone == user.Phone);
                    clientId = client != null ? client.ClientID : 0;
                }

                if (clientId == 0)
                {
                    var userFull = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                    if (userFull != null)
                    {
                        var client = Connect.salon.Clients
                            .FirstOrDefault(c => c.FirstName == userFull.FirstName && c.LastName == userFull.LastName);
                        clientId = client != null ? client.ClientID : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatuses()
        {
            try
            {
                var statuses = Connect.salon.AppointmentStatuses.ToList();
                StatusCombo.Items.Add(new ComboBoxItem { Content = "Все статусы", Tag = 0 });
                foreach (var st in statuses)
                {
                    StatusCombo.Items.Add(new ComboBoxItem { Content = st.StatusName, Tag = st.StatusID });
                }
                StatusCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAppointments(string searchText = "", int? statusId = null)
        {
            try
            {
                if (clientId == 0)
                {
                    AppointmentsGrid.ItemsSource = null;
                    return;
                }

                var appointmentsQuery = from a in Connect.salon.Appointments
                                        join u in Connect.salon.Users on a.UserID equals u.UserID
                                        join s in Connect.salon.Services on a.ServiceID equals s.ServiceID
                                        join st in Connect.salon.AppointmentStatuses on a.StatusID equals st.StatusID
                                        where a.ClientID == clientId
                                        select new
                                        {
                                            MasterName = u.LastName + " " + u.FirstName,
                                            ServiceName = s.ServiceName,
                                            Date = a.AppointmentDate,
                                            StartTime = a.StartTime,
                                            StatusName = st.StatusName,
                                            Price = s.Price,
                                            Notes = a.Notes
                                        };

                if (statusId.HasValue && statusId.Value > 0)
                {
                    var selectedStatus = ((ComboBoxItem)StatusCombo.SelectedItem).Content.ToString();
                    appointmentsQuery = appointmentsQuery.Where(a => a.StatusName == selectedStatus);
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    string search = searchText.ToLower();
                    appointmentsQuery = appointmentsQuery.Where(a =>
                        a.MasterName.ToLower().Contains(search) ||
                        a.ServiceName.ToLower().Contains(search) ||
                        (a.Notes != null && a.Notes.ToLower().Contains(search)));
                }

                var appointments = appointmentsQuery
                    .OrderByDescending(a => a.Date)
                    .ThenBy(a => a.StartTime)
                    .ToList();

                var result = appointments.Select(a => new
                {
                    a.MasterName,
                    a.ServiceName,
                    a.Date,
                    a.StartTime,
                    a.StatusName,
                    StatusColor = GetStatusColor(a.StatusName),
                    a.Price,
                    a.Notes
                }).ToList();

                AppointmentsGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private SolidColorBrush GetStatusColor(string statusName)
        {
            switch (statusName)
            {
                case "Выполнено":
                    return new SolidColorBrush(Color.FromRgb(40, 167, 69));
                case "Забронировано":
                    return new SolidColorBrush(Color.FromRgb(255, 193, 7));
                case "Подтверждено":
                    return new SolidColorBrush(Color.FromRgb(0, 123, 255));
                case "Отменено":
                case "Отменено клиентом":
                    return new SolidColorBrush(Color.FromRgb(220, 53, 69));
                case "Не явился":
                    return new SolidColorBrush(Color.FromRgb(108, 117, 125));
                default:
                    return new SolidColorBrush(Color.FromRgb(52, 58, 64));
            }
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            var addDialog = new AddAppointmentDialog();
            if (addDialog.ShowDialog() == true)
            {
                int? selectedStatusId = null;
                if (StatusCombo.SelectedItem != null)
                {
                    var selected = (ComboBoxItem)StatusCombo.SelectedItem;
                    int id = (int)selected.Tag;
                    if (id != 0)
                    {
                        selectedStatusId = id;
                    }
                }
                LoadAppointments(SearchBox.Text, selectedStatusId);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            StatusCombo.SelectedIndex = 0;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? selectedStatusId = null;
            if (StatusCombo.SelectedItem != null)
            {
                var selected = (ComboBoxItem)StatusCombo.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0)
                {
                    selectedStatusId = id;
                }
            }
            LoadAppointments(SearchBox.Text, selectedStatusId);
        }

        private void Status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int? selectedStatusId = null;
            if (StatusCombo.SelectedItem != null)
            {
                var selected = (ComboBoxItem)StatusCombo.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0)
                {
                    selectedStatusId = id;
                }
            }
            LoadAppointments(SearchBox.Text, selectedStatusId);
        }
    }
}