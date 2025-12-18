namespace GiftLab.Models
{
    public class AdminOrderFilterViewModel
    {
        public string? Keyword { get; set; }
        public string? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }
    }
}
