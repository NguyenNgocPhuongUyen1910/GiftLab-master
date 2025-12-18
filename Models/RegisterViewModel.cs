using System;
using System.ComponentModel.DataAnnotations;

namespace GiftLab.Models
{
    public class RegisterViewModelNew
    {
        [Required(ErrorMessage = "Vui lòng nhập Họ")]
        public string Ho { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập Tên")]
        public string Ten { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Giới tính")]
        public string GioiTinh { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
