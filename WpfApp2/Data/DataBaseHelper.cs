using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WpfApp2.Models;

namespace WpfApp2.Data
{
    public static class DatabaseHelper
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=Pixel;Trusted_Connection=True;";

        private static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static User Authenticate(string login, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT ID, FullName, Role, Login, Password FROM Users WHERE Login=@l AND Password=@p", conn))
                {
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return new User
                        {
                            ID = r.GetInt32(0),
                            FullName = r.GetString(1),
                            Role = r.GetString(2),
                            Login = r.GetString(3),
                            Password = r.GetString(4)
                        };
                    }
                }
            }
        }

        public static List<Product> GetProducts()
        {
            var list = new List<Product>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT Articul, Name, Description, Category, Manufacturer, Supplier, " +
                    "Price, Unit, Count, Discount, Photo FROM Products ORDER BY Articul", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(ReadProduct(r));
                }
            }
            return list;
        }

        public static Product GetProduct(string articul)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT Articul, Name, Description, Category, Manufacturer, Supplier, " +
                    "Price, Unit, Count, Discount, Photo FROM Products WHERE Articul=@a", conn))
                {
                    cmd.Parameters.AddWithValue("@a", articul);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return ReadProduct(r);
                    }
                }
            }
        }

        private static Product ReadProduct(SqlDataReader r)
        {
            return new Product
            {
                Articul = r.GetString(0),
                Name = r.GetString(1),
                Description = r.GetString(2),
                Category = r.GetString(3),
                Manufacturer = r.GetString(4),
                Supplier = r.GetString(5),
                Price = r.GetDecimal(6),
                Unit = r.GetString(7),
                Count = (int)r.GetDecimal(8),
                Discount = r.GetDecimal(9),
                Photo = r.IsDBNull(10) ? null : r.GetString(10)
            };
        }

        public static string GetNextProductArticul()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Articul FROM Products", conn))
                using (var r = cmd.ExecuteReader())
                {
                    int max = 0;
                    while (r.Read())
                    {
                        string a = r.GetString(0);
                        if (a != null && a.StartsWith("PX-") &&
                            int.TryParse(a.Substring(3), out int n) && n > max) max = n;
                    }
                    return "PX-" + (max + 1).ToString("D3");
                }
            }
        }

        public static void AddProduct(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO Products (Articul, Name, Description, Category, Manufacturer, Supplier, " +
                    "Price, Unit, Count, Discount, Photo) " +
                    "VALUES (@a, @n, @d, @c, @m, @s, @p, @u, @cnt, @disc, @ph)", conn))
                {
                    cmd.Parameters.AddWithValue("@a", p.Articul);
                    cmd.Parameters.AddWithValue("@n", p.Name);
                    cmd.Parameters.AddWithValue("@d", p.Description ?? "");
                    cmd.Parameters.AddWithValue("@c", p.Category);
                    cmd.Parameters.AddWithValue("@m", p.Manufacturer ?? "");
                    cmd.Parameters.AddWithValue("@s", p.Supplier);
                    cmd.Parameters.AddWithValue("@p", p.Price);
                    cmd.Parameters.AddWithValue("@u", p.Unit ?? "");
                    cmd.Parameters.AddWithValue("@cnt", p.Count);
                    cmd.Parameters.AddWithValue("@disc", p.Discount);
                    cmd.Parameters.AddWithValue("@ph", (object)p.Photo ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateProduct(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE Products SET Name=@n, Description=@d, Category=@c, Manufacturer=@m, " +
                    "Supplier=@s, Price=@p, Unit=@u, Count=@cnt, Discount=@disc, Photo=@ph " +
                    "WHERE Articul=@a", conn))
                {
                    cmd.Parameters.AddWithValue("@a", p.Articul);
                    cmd.Parameters.AddWithValue("@n", p.Name);
                    cmd.Parameters.AddWithValue("@d", p.Description ?? "");
                    cmd.Parameters.AddWithValue("@c", p.Category);
                    cmd.Parameters.AddWithValue("@m", p.Manufacturer ?? "");
                    cmd.Parameters.AddWithValue("@s", p.Supplier);
                    cmd.Parameters.AddWithValue("@p", p.Price);
                    cmd.Parameters.AddWithValue("@u", p.Unit ?? "");
                    cmd.Parameters.AddWithValue("@cnt", p.Count);
                    cmd.Parameters.AddWithValue("@disc", p.Discount);
                    cmd.Parameters.AddWithValue("@ph", (object)p.Photo ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteProduct(string articul)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Products WHERE Articul=@a", conn))
                {
                    cmd.Parameters.AddWithValue("@a", articul);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool IsProductInOrders(string articul)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Order_Items WHERE ProductArticul=@a", conn))
                {
                    cmd.Parameters.AddWithValue("@a", articul);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public static bool IsPhotoUsedByOther(string photoPath, string excludeArticul)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Products WHERE Photo=@p AND Articul<>@a", conn))
                {
                    cmd.Parameters.AddWithValue("@p", photoPath);
                    cmd.Parameters.AddWithValue("@a", excludeArticul);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public static List<string> GetDistinctCategories()
        {
            var list = new List<string>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DISTINCT Category FROM Products ORDER BY Category", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(r.GetString(0));
                }
            }
            return list;
        }

        public static List<string> GetDistinctSuppliers()
        {
            var list = new List<string>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DISTINCT Supplier FROM Products ORDER BY Supplier", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(r.GetString(0));
                }
            }
            return list;
        }

        public static List<Order> GetOrders()
        {
            var list = new List<Order>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT Articul, Status, Address, OrderDate, GetDate FROM Orders ORDER BY Articul", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Order
                        {
                            Articul = r.GetString(0),
                            Status = r.GetString(1),
                            Address = r.GetString(2),
                            OrderDate = r.GetDateTime(3),
                            GetDate = r.GetDateTime(4)
                        });
                    }
                }
            }
            return list;
        }

        public static string GetNextOrderArticul()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Articul FROM Orders", conn))
                using (var r = cmd.ExecuteReader())
                {
                    int max = 0;
                    while (r.Read())
                    {
                        string a = r.GetString(0);
                        if (a != null && a.StartsWith("PX-O") &&
                            int.TryParse(a.Substring(4), out int n) && n > max) max = n;
                    }
                    return "PX-O" + (max + 1).ToString("D3");
                }
            }
        }

        public static void AddOrder(Order o)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO Orders (Articul, Status, Address, OrderDate, GetDate) " +
                    "VALUES (@a, @s, @ad, @od, @gd)", conn))
                {
                    cmd.Parameters.AddWithValue("@a", o.Articul);
                    cmd.Parameters.AddWithValue("@s", o.Status);
                    cmd.Parameters.AddWithValue("@ad", o.Address);
                    cmd.Parameters.AddWithValue("@od", o.OrderDate);
                    cmd.Parameters.AddWithValue("@gd", o.GetDate);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateOrder(Order o)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE Orders SET Status=@s, Address=@ad, OrderDate=@od, GetDate=@gd WHERE Articul=@a", conn))
                {
                    cmd.Parameters.AddWithValue("@a", o.Articul);
                    cmd.Parameters.AddWithValue("@s", o.Status);
                    cmd.Parameters.AddWithValue("@ad", o.Address);
                    cmd.Parameters.AddWithValue("@od", o.OrderDate);
                    cmd.Parameters.AddWithValue("@gd", o.GetDate);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOrder(string articul)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var c1 = new SqlCommand("DELETE FROM Order_Items WHERE OrderArticul=@a", conn, tx))
                        {
                            c1.Parameters.AddWithValue("@a", articul);
                            c1.ExecuteNonQuery();
                        }
                        using (var c2 = new SqlCommand("DELETE FROM Orders WHERE Articul=@a", conn, tx))
                        {
                            c2.Parameters.AddWithValue("@a", articul);
                            c2.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}