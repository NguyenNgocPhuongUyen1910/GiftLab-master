namespace GiftLab.Models
{
    public class AdminOrderDetailViewModel
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; } = "";
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Status { get; set; } = "";
        public List<Item> Items { get; set; } = new();
        public int Total { get; set; }

        public class Item
        {
            public string ProductName { get; set; } = "";
            public int Quantity { get; set; }
            public int Price { get; set; }
            public int Total => Quantity * Price;
        }
    }

}
