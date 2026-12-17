using System;

namespace WpfApp2.Models
{
    public class Order
    {
        public string Articul { get; set; }
        public string Status { get; set; }
        public string Address { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime GetDate { get; set; }
    }
}
