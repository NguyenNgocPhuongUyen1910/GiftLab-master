using System.ComponentModel.DataAnnotations;

namespace GiftLab.Models
{
    public class UpdateProfileViewModel
    {
        public int AccountID { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(150)]
        public string Fullname { get; set; } = null!;

        [EmailAddress]
        public string Email { get; set; } = null!;

        [StringLength(12)]
        public string? Phone { get; set; }
    }
}
