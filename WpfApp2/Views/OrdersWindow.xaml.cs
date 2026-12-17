using System;
using System.Windows;
using System.Windows.Input;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Views
{
    public partial class OrdersWindow : Window
    {
        private readonly User _user;
        private bool IsAdmin => _user != null && _user.Role == "Администратор";

        public OrdersWindow(User user)
        {
            InitializeComponent();
            _user = user;

            if (IsAdmin)
            {
                btnAddOrder.Visibility = Visibility.Visible;
                dgOrders.MouseDoubleClick += DgOrders_MouseDoubleClick;
            }
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dgOrders.ItemsSource = DatabaseHelper.GetOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!IsAdmin) return;
            if (!(dgOrders.SelectedItem is Order o)) return;

            var win = new OrderEditWindow(o) { Owner = this };
            if (win.ShowDialog() == true) LoadOrders();
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin) return;
            var win = new OrderEditWindow(null) { Owner = this };
            if (win.ShowDialog() == true) LoadOrders();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}

