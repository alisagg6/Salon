using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;

namespace Salon.Pages
{
    public partial class MasterAppointmentsPage : Page
    {
        public MasterAppointmentsPage()
        {
            InitializeComponent();
            LoadStatuses();
            LoadAppointments();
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
                var appointments = from a in Connect.salon.Appointments
                                   join c in Connect.salon.Clients on a.ClientID equals c.ClientID
                                   join s in Connect.salon.Services on a.ServiceID equals s.ServiceID
                                   join st in Connect.salon.AppointmentStatuses on a.StatusID equals st.StatusID
                                   where a.UserID == App.CurrentUserId
                                   select new
                                   {
                                       ClientName = c.LastName + " " + c.FirstName + (string.IsNullOrEmpty(c.MiddleName) ? "" : " " + c.MiddleName),
                                       s.ServiceName,
                                       Date = a.AppointmentDate,
                                       a.StartTime,
                                       StatusName = st.StatusName,
                                       s.Price,
                                       a.Notes
                                   };

                if (statusId.HasValue && statusId.Value > 0)
                {
                    var selectedStatus = ((ComboBoxItem)StatusCombo.SelectedItem).Content.ToString();
                    appointments = appointments.Where(a => a.StatusName == selectedStatus);
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    string search = searchText.ToLower();
                    appointments = appointments.Where(a =>
                        a.ClientName.ToLower().Contains(search) ||
                        a.ServiceName.ToLower().Contains(search) ||
                        (a.Notes != null && a.Notes.ToLower().Contains(search)));
                }

                var result = appointments
                    .OrderByDescending(a => a.Date)
                    .ThenBy(a => a.StartTime)
                    .ToList();

                AppointmentsGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            StatusCombo.SelectedIndex = 0;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? statusId = null;
            if (StatusCombo.SelectedItem != null)
            {
                var selected = (ComboBoxItem)StatusCombo.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0) statusId = id;
            }
            LoadAppointments(SearchBox.Text, statusId);
        }

        private void Status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int? statusId = null;
            if (StatusCombo.SelectedItem != null)
            {
                var selected = (ComboBoxItem)StatusCombo.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0) statusId = id;
            }
            LoadAppointments(SearchBox.Text, statusId);
        }
    }
}