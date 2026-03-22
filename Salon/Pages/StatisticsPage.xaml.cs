using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;

namespace Salon.Pages
{
    public partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();
            LoadStatistics();
            LoadRevenue();
            LoadMastersRating();
        }

        private void LoadStatistics()
        {
            try
            {
                int totalClients = Connect.salon.Clients.Count(c => c.IsActive == true);
                txtTotalClients.Text = totalClients.ToString();

                int totalServices = Connect.salon.Services.Count(s => s.IsActive == true);
                txtTotalServices.Text = totalServices.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRevenue()
        {
            try
            {
                var payments = (from p in Connect.salon.Payments
                                join a in Connect.salon.Appointments on p.AppointmentID equals a.AppointmentID
                                where a.StatusID == 3
                                select new
                                {
                                    p.PaymentDate,
                                    p.Amount
                                }).ToList();

                var revenue = payments
                    .GroupBy(p => p.PaymentDate.Date)
                    .Select(g => new
                    {
                        PaymentDate = g.Key,
                        TransactionsCount = g.Count(),
                        TotalAmount = g.Sum(x => x.Amount)
                    })
                    .OrderByDescending(r => r.PaymentDate)
                    .Take(30)
                    .ToList();

                dgRevenue.ItemsSource = revenue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки выручки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadMastersRating()
        {
            try
            {
                var masters = Connect.salon.Users
                    .Where(u => (u.RoleID == 2 || u.RoleID == 3) && u.IsActive == true)
                    .ToList();

                var rating = masters.Select(m => new
                {
                    MasterName = m.LastName + " " + m.FirstName,
                    PositionName = GetPositionName(m.PositionID),
                    TotalAppointments = Connect.salon.Appointments.Count(a => a.UserID == m.UserID && a.StatusID == 3),
                    TotalRevenue = GetMasterRevenue(m.UserID)
                })
                .OrderByDescending(r => r.TotalRevenue)
                .ToList();

                dgMasters.ItemsSource = rating;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рейтинга мастеров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetPositionName(int? positionId)
        {
            if (!positionId.HasValue) return "Мастер";

            var position = Connect.salon.Positions
                .FirstOrDefault(p => p.PositionID == positionId.Value);

            return position != null ? position.PositionName : "Мастер";
        }

        private decimal GetMasterRevenue(int userId)
        {
            try
            {
                var payments = from a in Connect.salon.Appointments
                               join p in Connect.salon.Payments on a.AppointmentID equals p.AppointmentID
                               where a.UserID == userId && a.StatusID == 3
                               select p.Amount;

                if (payments.Any())
                {
                    return payments.Sum();
                }
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}