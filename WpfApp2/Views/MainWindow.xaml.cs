using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Views
{
    public partial class MainWindow : Window
    {
        private readonly User _user;
        private List<Product> _allProducts = new List<Product>();

        public MainWindow(User user)
        {
            InitializeComponent();
            _user = user;
            SetupRole();
            LoadProducts();
        }

        private bool IsGuest => _user == null;
        private bool IsManager => _user != null && _user.Role == "Менеджер";
        private bool IsAdmin => _user != null && _user.Role == "Администратор";

        private void SetupRole()
        {
            txtUserInfo.Text = IsGuest ? "Гость" : _user.FullName;

            if (IsManager || IsAdmin)
            {
                pnlFilters.Visibility = Visibility.Visible;
                btnOrders.Visibility = Visibility.Visible;
                lstProducts.MouseDoubleClick += LstProducts_MouseDoubleClick;
            }
            if (IsAdmin)
            {
                btnAddProduct.Visibility = Visibility.Visible;
            }
        }

        private void LoadProducts()
        {
            try
            {
                _allProducts = DatabaseHelper.GetProducts();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> result = _allProducts;

            string query = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                var tokens = query.ToLowerInvariant()
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                result = result.Where(p => tokens.All(t =>
                    (p.Name ?? "").ToLowerInvariant().Contains(t) ||
                    (p.Description ?? "").ToLowerInvariant().Contains(t) ||
                    (p.Category ?? "").ToLowerInvariant().Contains(t) ||
                    (p.Manufacturer ?? "").ToLowerInvariant().Contains(t) ||
                    (p.Supplier ?? "").ToLowerInvariant().Contains(t)));
            }

            int fi = cmbFilter.SelectedIndex;
            if (fi == 1) result = result.Where(p => p.Discount >= 0m && p.Discount < 10m);
            else if (fi == 2) result = result.Where(p => p.Discount >= 10m && p.Discount < 20m);
            else if (fi == 3) result = result.Where(p => p.Discount >= 20m);

            int si = cmbSort.SelectedIndex;
            if (si == 1) result = result.OrderBy(p => p.Price);
            else if (si == 2) result = result.OrderByDescending(p => p.Price);
            else if (si == 3) result = result.OrderBy(p => p.Count);
            else if (si == 4) result = result.OrderByDescending(p => p.Count);

            lstProducts.ItemsSource = result.ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void LstProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!IsAdmin) return;
            if (!(lstProducts.SelectedItem is Product p)) return;

            var win = new ProductEditWindow(p) { Owner = this };
            if (win.ShowDialog() == true) LoadProducts();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin) return;
            var win = new ProductEditWindow(null) { Owner = this };
            if (win.ShowDialog() == true) LoadProducts();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            var win = new OrdersWindow(_user) { Owner = this };
            win.ShowDialog();
            LoadProducts();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
