namespace GiftLab.ViewModels
{
    public class OrderListViewModel
    {
        public int OrderID { get; set; }
        public DateTime? OrderDate { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; } = "";
    }
}
