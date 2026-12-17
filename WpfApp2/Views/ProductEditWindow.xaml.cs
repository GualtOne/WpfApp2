using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Views
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product _original;
        private readonly bool _isEdit;
        private string _newPhotoFullPath;
        private string _oldPhotoRelPath;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _original = product;
            _isEdit = product != null;

            LoadComboData();

            if (_isEdit)
            {
                Title = "Редактирование товара — Пиксель";
                btnDelete.Visibility = Visibility.Visible;
                LoadProduct(product);
            }
            else
            {
                Title = "Добавление товара — Пиксель";
                txtArticul.Text = DatabaseHelper.GetNextProductArticul();
                cmbCategory.SelectedIndex = 0;
                cmbSupplier.SelectedIndex = 0;
                txtPrice.Text = "0,00";
                txtCount.Text = "0";
                txtDiscount.Text = "0,00";
                txtUnit.Text = "шт.";
                imgPhoto.Source = LoadPlaceholder();
            }
        }

        private void LoadComboData()
        {
            var cats = DatabaseHelper.GetDistinctCategories();
            if (cats.Count == 0)
                cats = new List<string> { "Клавиатуры", "Мыши", "Гарнитуры", "Веб-камеры", "Коврики", "USB-концентраторы" };
            cmbCategory.ItemsSource = cats;

            var sups = DatabaseHelper.GetDistinctSuppliers();
            if (sups.Count == 0)
                sups = new List<string> { "ООО «ТехноСклад»", "ООО «Вектор Поставка»", "АО «Цифровой опт»", "ООО «Периферия Плюс»" };
            cmbSupplier.ItemsSource = sups;
        }

        private void LoadProduct(Product p)
        {
            txtArticul.Text = p.Articul;
            txtName.Text = p.Name;
            txtDescription.Text = p.Description;
            txtManufacturer.Text = p.Manufacturer;
            txtPrice.Text = p.Price.ToString("F2");
            txtUnit.Text = p.Unit;
            txtCount.Text = p.Count.ToString();
            txtDiscount.Text = p.Discount.ToString("F2");
            _oldPhotoRelPath = p.Photo;

            if (!string.IsNullOrEmpty(p.Category))
            {
                if (!cmbCategory.Items.Contains(p.Category))
                    ((List<string>)cmbCategory.ItemsSource).Add(p.Category);
                cmbCategory.SelectedItem = p.Category;
            }
            if (!string.IsNullOrEmpty(p.Supplier))
            {
                if (!cmbSupplier.Items.Contains(p.Supplier))
                    ((List<string>)cmbSupplier.ItemsSource).Add(p.Supplier);
                cmbSupplier.SelectedItem = p.Supplier;
            }

            if (!string.IsNullOrWhiteSpace(p.Photo))
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, p.Photo);
                imgPhoto.Source = File.Exists(full)
                    ? new BitmapImage(new Uri(full))
                    : LoadPlaceholder();
            }
            else
            {
                imgPhoto.Source = LoadPlaceholder();
            }
        }

        private BitmapImage LoadPlaceholder()
        {
            string ph = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
            return File.Exists(ph) ? new BitmapImage(new Uri(ph)) : null;
        }

        private void btnPickPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp|Все файлы|*.*"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _newPhotoFullPath = ResizeAndSave(dlg.FileName, txtArticul.Text);
                imgPhoto.Source = new BitmapImage(new Uri(_newPhotoFullPath));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить изображение: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ResizeAndSave(string sourcePath, string articul)
        {
            using (var img = System.Drawing.Image.FromFile(sourcePath))
            {
                const int maxW = 300, maxH = 200;
                double scale = Math.Min((double)maxW / img.Width, (double)maxH / img.Height);
                if (scale > 1.0) scale = 1.0;
                int newW = Math.Max(1, (int)Math.Round(img.Width * scale));
                int newH = Math.Max(1, (int)Math.Round(img.Height * scale));

                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                Directory.CreateDirectory(dir);
                string savePath = Path.Combine(dir, articul + ".png");

                using (var bmp = new System.Drawing.Bitmap(newW, newH))
                {
                    using (var g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(img, 0, 0, newW, newH);
                    }
                    bmp.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                }
                return savePath;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите наименование товара.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cmbCategory.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cmbSupplier.SelectedItem == null)
                {
                    MessageBox.Show("Выберите поставщика.", "Проверка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
                {
                    MessageBox.Show("Цена должна быть неотрицательной (сотые доли через запятую).",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!int.TryParse(txtCount.Text, out int count) || count < 0)
                {
                    MessageBox.Show("Количество — целое неотрицательное число.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(txtDiscount.Text.Replace(',', '.'),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out decimal discount)
                    || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Скидка — от 0 до 100% с точностью до сотых.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string photoRel = _oldPhotoRelPath;
                if (_newPhotoFullPath != null)
                    photoRel = "images/" + Path.GetFileName(_newPhotoFullPath);

                var p = new Product
                {
                    Articul = txtArticul.Text,
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text ?? "",
                    Category = cmbCategory.SelectedItem.ToString(),
                    Manufacturer = txtManufacturer.Text ?? "",
                    Supplier = cmbSupplier.SelectedItem.ToString(),
                    Price = Math.Round(price, 2),
                    Unit = txtUnit.Text ?? "",
                    Count = count,
                    Discount = Math.Round(discount, 2),
                    Photo = photoRel
                };

                if (_isEdit)
                {
                    DatabaseHelper.UpdateProduct(p);
                    if (_newPhotoFullPath != null &&
                        !string.IsNullOrEmpty(_oldPhotoRelPath) &&
                        _oldPhotoRelPath != photoRel &&
                        _oldPhotoRelPath != "images/picture.png")
                    {
                        if (!DatabaseHelper.IsPhotoUsedByOther(_oldPhotoRelPath, p.Articul))
                        {
                            try
                            {
                                string oldFull = Path.Combine(
                                    AppDomain.CurrentDomain.BaseDirectory, _oldPhotoRelPath);
                                if (File.Exists(oldFull)) File.Delete(oldFull);
                            }
                            catch { /* ignore */ }
                        }
                    }
                }
                else
                {
                    DatabaseHelper.AddProduct(p);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEdit) return;

            if (DatabaseHelper.IsProductInOrders(_original.Articul))
            {
                MessageBox.Show("Товар входит в заказ и не может быть удалён.",
                    "Запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var r = MessageBox.Show(
                $"Удалить товар {_original.Articul} «{_original.Name}»? Действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (r != MessageBoxResult.OK) return;

            try
            {
                DatabaseHelper.DeleteProduct(_original.Articul);

                if (!string.IsNullOrEmpty(_original.Photo) &&
                    _original.Photo != "images/picture.png" &&
                    !DatabaseHelper.IsPhotoUsedByOther(_original.Photo, _original.Articul))
                {
                    try
                    {
                        string full = Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory, _original.Photo);
                        if (File.Exists(full)) File.Delete(full);
                    }
                    catch { /* ignore */ }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}