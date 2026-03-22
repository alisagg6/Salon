using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Salon.db;

namespace Salon.Pages
{
    public partial class ServicesPage : Page
    {
        public ServicesPage()
        {
            InitializeComponent();
            LoadCategories();
            LoadServices();
        }

        private void LoadCategories()
        {
            try
            {
                var categories = Connect.salon.ServiceCategories.ToList();
                cmbCategory.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = 0 });
                foreach (var cat in categories)
                {
                    cmbCategory.Items.Add(new ComboBoxItem { Content = cat.CategoryName, Tag = cat.CategoryID });
                }
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadServices(string searchText = "", int? categoryId = null)
        {
            try
            {
                var services = from s in Connect.salon.Services
                               join c in Connect.salon.ServiceCategories on s.CategoryID equals c.CategoryID
                               where s.IsActive == true
                               select new
                               {
                                   s.ServiceID,
                                   s.ServiceName,
                                   CategoryName = c.CategoryName,
                                   s.DurationMinutes,
                                   s.Price,
                                   s.Description
                               };

                if (categoryId.HasValue)
                {
                    if (categoryId.Value > 0)
                    {
                        var selectedCategory = ((ComboBoxItem)cmbCategory.SelectedItem).Content.ToString();
                        services = services.Where(s => s.CategoryName == selectedCategory);
                    }
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    string search = searchText.ToLower();
                    services = services.Where(s =>
                        s.ServiceName.ToLower().Contains(search) ||
                        (s.Description != null && s.Description.ToLower().Contains(search)));
                }

                ServicesGrid.ItemsSource = services.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            cmbCategory.SelectedIndex = 0;
        }

        private void Category_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int? filterCategoryId = null;
            if (cmbCategory.SelectedItem != null)
            {
                var selected = (ComboBoxItem)cmbCategory.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0)
                {
                    filterCategoryId = id;
                }
            }
            LoadServices(SearchBox.Text, filterCategoryId);
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? filterCategoryId = null;
            if (cmbCategory.SelectedItem != null)
            {
                var selected = (ComboBoxItem)cmbCategory.SelectedItem;
                int id = (int)selected.Tag;
                if (id != 0)
                {
                    filterCategoryId = id;
                }
            }
            LoadServices(SearchBox.Text, filterCategoryId);
        }
    }
}