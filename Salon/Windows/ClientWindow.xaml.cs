using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.Pages;
using Salon.db;

namespace Salon.Windows
{
    public partial class ClientWindow : Window
    {
        private Button currentButton;

        public ClientWindow()
        {
            InitializeComponent();
            LoadUserInfo();

            SetActiveButton(MyAppointmentsBtn);
            ContentFrame.Navigate(new ClientAppointmentsPage());
        }

        private void LoadUserInfo()
        {
            UserInfoText.Text = $"{App.CurrentUserFullName} (Клиент)";
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;

            SetActiveButton(clickedButton);

            string tag = clickedButton.Tag.ToString();

            switch (tag)
            {
                case "MyAppointments":
                    ContentFrame.Navigate(new ClientAppointmentsPage());
                    break;
                case "Services":
                    ContentFrame.Navigate(new ServicesPage());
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
            MyAppointmentsBtn.Style = (Style)FindResource("NavButton");
            ServicesBtn.Style = (Style)FindResource("NavButton");
            ProfileBtn.Style = (Style)FindResource("NavButton");
        }

        private void ShowProfileDialog()
        {
            var client = GetClientData();

            var profileWindow = new Window
            {
                Title = "Мой профиль",
                Width = 480,
                Height = 550,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = (System.Windows.Media.Brush)FindResource("BackgroundGradient")
            };

            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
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
                FontSize = 70,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            });

            AddProfileInfo(stackPanel, "Имя пользователя:", App.CurrentUserName);
            AddProfileInfo(stackPanel, "ФИО:", App.CurrentUserFullName);
            AddProfileInfo(stackPanel, "Роль:", App.CurrentUserRole);
            AddProfileInfo(stackPanel, "Телефон:", client?.Phone ?? "Не указан");
            AddProfileInfo(stackPanel, "Email:", client?.Email ?? "Не указан");
            AddProfileInfo(stackPanel, "Дата регистрации:", client?.RegistrationDate.ToString("dd.MM.yyyy") ?? "Не указана");

            stackPanel.Children.Add(new Border
            {
                Height = 1,
                Background = (System.Windows.Media.Brush)FindResource("PrimaryBrush"),
                Margin = new Thickness(0, 15, 0, 15),
                Opacity = 0.3
            });

            AddStatsInfo(stackPanel, "📊 Всего посещений:", client?.TotalVisits.ToString() ?? "0");
            AddStatsInfo(stackPanel, "💰 Всего потрачено:", $"{client?.TotalSpent:N0} руб.");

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
            scrollViewer.Content = mainPanel;
            profileWindow.Content = scrollViewer;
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

        private void AddStatsInfo(StackPanel panel, string label, string value)
        {
            var grid = new Grid
            {
                Margin = new Thickness(0, 5, 0, 5)
            };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            grid.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 10, 0)
            });
            Grid.SetColumn(grid.Children[0], 0);

            grid.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = 13,
                Foreground = (System.Windows.Media.Brush)FindResource("PrimaryBrush"),
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Right
            });
            Grid.SetColumn(grid.Children[1], 1);

            panel.Children.Add(grid);
        }

        private Clients GetClientData()
        {
            try
            {
                var user = Connect.salon.Users.FirstOrDefault(u => u.UserID == App.CurrentUserId);
                if (user != null)
                {
                    var client = Connect.salon.Clients
                        .FirstOrDefault(c => c.Email == user.Email || c.Phone == user.Phone);
                    if (client != null) return client;

                    client = Connect.salon.Clients
                        .FirstOrDefault(c => c.FirstName == user.FirstName && c.LastName == user.LastName);
                    return client;
                }
                return null;
            }
            catch
            {
                return null;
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