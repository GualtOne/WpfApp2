using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Views
{
    public partial class OrderEditWindow : Window
    {
        private readonly Order _original;
        private readonly bool _isEdit;

        public OrderEditWindow(Order order)
        {
            InitializeComponent();
            _original = order;
            _isEdit = order != null;

            if (_isEdit)
            {
                Title = "Редактирование заказа — Пиксель";
                btnDelete.Visibility = Visibility.Visible;
                LoadOrder(order);
            }
            else
            {
                Title = "Добавление заказа — Пиксель";
                txtArticul.Text = DatabaseHelper.GetNextOrderArticul();
                cmbStatus.SelectedIndex = 0;
                dpOrderDate.SelectedDate = DateTime.Today;
                dpGetDate.SelectedDate = DateTime.Today.AddDays(1);
            }
        }

        private void LoadOrder(Order o)
        {
            txtArticul.Text = o.Articul;
            txtAddress.Text = o.Address;
            dpOrderDate.SelectedDate = o.OrderDate;
            dpGetDate.SelectedDate = o.GetDate;

            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if ((string)item.Content == o.Status)
                {
                    cmbStatus.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите статус заказа.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Введите адрес пункта выдачи.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (dpOrderDate.SelectedDate == null || dpGetDate.SelectedDate == null)
                {
                    MessageBox.Show("Укажите даты заказа и выдачи.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (dpGetDate.SelectedDate.Value.Date < dpOrderDate.SelectedDate.Value.Date)
                {
                    MessageBox.Show("Дата выдачи не может предшествовать дате заказа.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var o = new Order
                {
                    Articul = txtArticul.Text,
                    Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString(),
                    Address = txtAddress.Text.Trim(),
                    OrderDate = dpOrderDate.SelectedDate.Value.Date,
                    GetDate = dpGetDate.SelectedDate.Value.Date
                };

                if (_isEdit) DatabaseHelper.UpdateOrder(o);
                else DatabaseHelper.AddOrder(o);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var r = MessageBox.Show(
                $"Удалить заказ {_original.Articul}? Связанные позиции также будут удалены. Действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (r != MessageBoxResult.OK) return;

            try
            {
                DatabaseHelper.DeleteOrder(_original.Articul);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}