using System.ComponentModel.DataAnnotations;

namespace GiftLab.Models
{
    public class ForgotPasswordViewModelNew
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = null!;
    }
}
