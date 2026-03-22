using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.Pages;
using Salon.db;

namespace Salon.Windows
{
    public partial class AdminWindow : Window
    {
        private Button currentButton;

        public AdminWindow()
        {
            try
            {
                InitializeComponent();
                LoadUserInfo();

                var btnClients = (Button)FindName("btnClients");
                if (btnClients != null)
                {
                    SetActiveButton(btnClients);
                }

                var mainFrame = (Frame)FindName("MainFrame");
                if (mainFrame != null)
                {
                    mainFrame.Navigate(new ClientsPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}");
            }
        }

        private void LoadUserInfo()
        {
            string userName = App.CurrentUserFullName;
            var txtUserInfo = (System.Windows.Controls.TextBlock)FindName("txtUserInfo");
            if (txtUserInfo != null)
            {
                txtUserInfo.Text = $"{userName} (Администратор)";
            }
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;

            SetActiveButton(clickedButton);

            string tag = clickedButton.Tag.ToString();
            var mainFrame = (Frame)FindName("MainFrame");

            switch (tag)
            {
                case "Clients":
                    if (mainFrame != null)
                        mainFrame.Navigate(new ClientsPage());
                    break;
                case "Services":
                    if (mainFrame != null)
                        mainFrame.Navigate(new ServicesPage());
                    break;
                case "Appointments":
                    if (mainFrame != null)
                        mainFrame.Navigate(new AppointmentsPage());
                    break;
                case "Statistics":
                    if (mainFrame != null)
                        mainFrame.Navigate(new StatisticsPage());
                    break;
                case "Profile":
                    ShowProfileDialog();
                    break;
            }
        }

        private void SetActiveButton(Button activeButton)
        {
            ResetButtonStyles();
            activeButton.Style = (Style)FindResource("ActiveNavButton");
            currentButton = activeButton;
        }

        private void ResetButtonStyles()
        {
            var btnClients = (Button)FindName("btnClients");
            var btnServices = (Button)FindName("btnServices");
            var btnAppointments = (Button)FindName("btnAppointments");
            var btnStatistics = (Button)FindName("btnStatistics");
            var btnProfile = (Button)FindName("btnProfile");

            if (btnClients != null)
                btnClients.Style = (Style)FindResource("NavButton");
            if (btnServices != null)
                btnServices.Style = (Style)FindResource("NavButton");
            if (btnAppointments != null)
                btnAppointments.Style = (Style)FindResource("NavButton");
            if (btnStatistics != null)
                btnStatistics.Style = (Style)FindResource("NavButton");
            if (btnProfile != null)
                btnProfile.Style = (Style)FindResource("NavButton");
        }

        private void ShowProfileDialog()
        {
            var profileWindow = new Window
            {
                Title = "Мой профиль",
                Width = 450,
                Height = 480,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = (System.Windows.Media.Brush)FindResource("BackgroundGradient")
            };

            var mainPanel = new Border
            {
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new CornerRadius(15),
                Margin = new Thickness(15),
                Padding = new Thickness(5)
            };

            var stackPanel = new StackPanel { Margin = new Thickness(25) };

            stackPanel.Children.Add(new TextBlock
            {
                Text = "👤",
                FontSize = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            });

            AddProfileInfo(stackPanel, "Имя пользователя:", App.CurrentUserName);
            AddProfileInfo(stackPanel, "ФИО:", App.CurrentUserFullName);
            AddProfileInfo(stackPanel, "Роль:", App.CurrentUserRole);
            AddProfileInfo(stackPanel, "Телефон:", GetUserPhone());
            AddProfileInfo(stackPanel, "Email:", GetUserEmail());
            AddProfileInfo(stackPanel, "Дата регистрации:", GetUserRegistrationDate());

            var closeButton = new Button
            {
                Content = "Закрыть",
                Width = 100,
                Height = 35,
                Margin = new Thickness(0, 20, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            closeButton.Click += (s, e) => profileWindow.Close();
            closeButton.Style = (Style)FindResource("ModernButton");
            stackPanel.Children.Add(closeButton);

            mainPanel.Child = stackPanel;
            profileWindow.Content = mainPanel;
            profileWindow.ShowDialog();
        }

        private void AddProfileInfo(StackPanel panel, string label, string value)
        {
            var grid = new Grid
            {
                Margin = new Thickness(0, 8, 0, 8)
            };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130, GridUnitType.Pixel) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            grid.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = (System.Windows.Media.Brush)FindResource("DarkBrush"),
                VerticalAlignment = VerticalAlignment.Center
            });
            Grid.SetColumn(grid.Children[0], 0);

            grid.Children.Add(new Border
            {
                Background = System.Windows.Media.Brushes.WhiteSmoke,
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 6, 10, 6),
                Child = new TextBlock
                {
                    Text = value ?? "Не указано",
                    FontSize = 13,
                    FontWeight = FontWeights.Normal
                }
            });
            Grid.SetColumn(grid.Children[1], 1);

            panel.Children.Add(grid);
        }

        private string GetUserPhone()
        {
            try
            {
                var user = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                return user?.Phone ?? "Не указан";
            }
            catch
            {
                return "Не указан";
            }
        }

        private string GetUserEmail()
        {
            try
            {
                var user = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                return user?.Email ?? "Не указан";
            }
            catch
            {
                return "Не указан";
            }
        }

        private string GetUserRegistrationDate()
        {
            try
            {
                var user = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                return user?.CreatedAt.ToString("dd.MM.yyyy") ?? "Не указана";
            }
            catch
            {
                return "Не указана";
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserId = 0;
            App.CurrentUserName = "";
            App.CurrentUserRole = "";
            App.CurrentUserFullName = "";

            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}