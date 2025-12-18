namespace GiftLab.Models
{
    public class AdminOrderViewModel
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime? OrderDate { get; set; }
        public int ProductCount { get; set; }
    }

}
