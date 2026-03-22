using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;
using Salon.Windows;

namespace Salon.Pages
{
    public partial class AppointmentsPage : Page
    {
        public AppointmentsPage()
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
                cmbStatus.Items.Add(new ComboBoxItem { Content = "Все статусы", Tag = 0 });
                foreach (var st in statuses)
                {
                    cmbStatus.Items.Add(new ComboBoxItem { Content = st.StatusName, Tag = st.StatusID });
                }
                cmbStatus.SelectedIndex = 0;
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
                                   join u in Connect.salon.Users on a.UserID equals u.UserID
                                   join s in Connect.salon.Services on a.ServiceID equals s.ServiceID
                                   join st in Connect.salon.AppointmentStatuses on a.StatusID equals st.StatusID
                                   select new
                                   {
                                       ClientName = c.LastName + " " + c.FirstName,
                                       MasterName = u.LastName + " " + u.FirstName,
                                       s.ServiceName,
                                       Date = a.AppointmentDate,
                                       a.StartTime,
                                       StatusName = st.StatusName,
                                       s.Price,
                                       a.Notes
                                   };

                if (statusId.HasValue && statusId.Value > 0)
                {
                    var selectedStatus = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
                    appointments = appointments.Where(a => a.StatusName == selectedStatus);
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    string search = searchText.ToLower();
                    appointments = appointments.Where(a =>
                        a.ClientName.ToLower().Contains(search) ||
                        a.MasterName.ToLower().Contains(search) ||
                        a.ServiceName.ToLower().Contains(search));
                }

                dgAppointments.ItemsSource = appointments
                    .OrderByDescending(a => a.Date)
                    .ThenBy(a => a.StartTime)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            var addDialog = new AddAppointmentDialog();
            if (addDialog.ShowDialog() == true)
            {
                int? statusId = null;
                if (cmbStatus.SelectedItem != null)
                {
                    var selected = (ComboBoxItem)cmbStatus.SelectedItem;
                    int id = (int)selected.Tag;
                    if (id != 0) statusId = id;
                }
                LoadAppointments(txtSearch.Text, statusId);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbStatus.SelectedIndex = 0;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? statusId = null;
            if (cmbStatus.SelectedItem != null)
            {
                var selected = (ComboBoxItem)cmbStatus.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0) statusId = id;
            }
            LoadAppointments(txtSearch.Text, statusId);
        }

        private void Status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int? statusId = null;
            if (cmbStatus.SelectedItem != null)
            {
                var selected = (ComboBoxItem)cmbStatus.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0) statusId = id;
            }
            LoadAppointments(txtSearch.Text, statusId);
        }
    }
}