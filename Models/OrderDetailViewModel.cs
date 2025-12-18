namespace GiftLab.ViewModels
{
    public class OrderDetailViewModel
    {
        public string ProductName { get; set; } = "";
        public string? Image { get; set; }
        public int Quantity { get; set; }
        public int Total { get; set; }
    }
}
