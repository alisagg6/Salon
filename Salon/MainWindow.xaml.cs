using System;
using System.Windows;
using System.Windows.Controls;
using Salon.Pages;

namespace Salon
{
    public partial class MainWindow : Window
    {
        private Button currentButton;

        public MainWindow()
        {
            InitializeComponent();
            LoadUserInfo();

            SetActiveButton(btnClients);
            MainFrame.Navigate(new ClientsPage());
        }

        private void LoadUserInfo()
        {
            string userRole = App.CurrentUserRole;
            string userName = App.CurrentUserFullName;

            if (userRole == "Администратор")
            {
                txtUserInfo.Text = $"{userName} (Администратор)";
            }
            else
            {
                txtUserInfo.Text = $"{userName} (Мастер)";
                if (btnStatistics != null) btnStatistics.Visibility = Visibility.Collapsed;
            }
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;

            SetActiveButton(clickedButton);

            string tag = clickedButton.Tag.ToString();

            switch (tag)
            {
                case "Clients":
                    MainFrame.Navigate(new ClientsPage());
                    break;
                case "Services":
                    MainFrame.Navigate(new ServicesPage());
                    break;
                case "Appointments":
                    MainFrame.Navigate(new AppointmentsPage());
                    break;
                case "Statistics":
                    if (App.CurrentUserRole == "Администратор")
                    {
                        MainFrame.Navigate(new StatisticsPage());
                    }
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
            btnClients.Style = (Style)FindResource("NavButton");
            btnServices.Style = (Style)FindResource("NavButton");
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
                Width = 400,
                Height = 350,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = (System.Windows.Media.Brush)FindResource("BackgroundGradient")
            };

            var stackPanel = new StackPanel { Margin = new Thickness(20) };

            stackPanel.Children.Add(new TextBlock
            {
                Text = "👤",
                FontSize = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            });

            AddProfileInfo(stackPanel, "Имя пользователя:", App.CurrentUserName);
            AddProfileInfo(stackPanel, "ФИО:", App.CurrentUserFullName);
            AddProfileInfo(stackPanel, "Роль:", App.CurrentUserRole);

            var closeButton = new Button
            {
                Content = "Закрыть",
                Width = 100,
                Height = 35,
                Margin = new Thickness(0, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            closeButton.Click += (s, e) => profileWindow.Close();
            closeButton.Style = (Style)FindResource("ModernButton");
            stackPanel.Children.Add(closeButton);

            profileWindow.Content = stackPanel;
            profileWindow.ShowDialog();
        }

        private void AddProfileInfo(StackPanel panel, string label, string value)
        {
            panel.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 12,
                Foreground = (System.Windows.Media.Brush)FindResource("DarkBrush"),
                Margin = new Thickness(0, 10, 0, 2)
            });
            panel.Children.Add(new Border
            {
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 5),
                Child = new TextBlock
                {
                    Text = value,
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold
                }
            });
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserId = 0;
            App.CurrentUserName = "";
            App.CurrentUserRole = "";
            App.CurrentUserFullName = "";

            var loginWindow = new Windows.LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}