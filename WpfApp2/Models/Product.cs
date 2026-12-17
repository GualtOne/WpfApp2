using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfApp2.Models
{
    public class Product
    {
        public string Articul { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int Count { get; set; }
        public decimal Discount { get; set; }
        public string Photo { get; set; }

        public bool HasDiscount => Discount > 0m;
        public bool HasBigDiscount => Discount > 20m;
        public bool IsOutOfStock => Count == 0;
        public decimal FinalPrice => Math.Round(Price * (1m - Discount / 100m), 2);
        public decimal DisplayPrice => HasDiscount ? FinalPrice : Price;

        public ImageSource ResolvedPhoto
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string full = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        Photo.Replace('/', Path.DirectorySeparatorChar));

                    if (File.Exists(full))
                        return LoadImage(full);
                }

                string ph = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
                if (File.Exists(ph))
                    return LoadImage(ph);


                return GeneratePlaceholder();
            }
        }

        private static BitmapImage LoadImage(string path)
        {
            var bmp = new BitmapImage();
            using (var fs = File.OpenRead(path))
            {
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = fs;
                bmp.EndInit();
            }
            bmp.Freeze();
            return bmp;
        }

        private static ImageSource GeneratePlaceholder()
        {
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(
                    new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F2F7FA")),
                    new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")), 1),
                    new Rect(0, 0, 300, 200));

                var ft = new FormattedText(
                    "Нет фото",
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Arial"),
                    16,
                    Brushes.Gray,
                    96);
                dc.DrawText(ft, new Point(300 / 2 - ft.Width / 2, 200 / 2 - ft.Height / 2));
            }

            var rtb = new RenderTargetBitmap(300, 200, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            rtb.Freeze();
            return rtb;
        }
    }
}
