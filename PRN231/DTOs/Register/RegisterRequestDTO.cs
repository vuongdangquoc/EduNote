using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Register
{
    public class RegisterRequestDTO
    {
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
        [MaxLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [MaxLength(100, ErrorMessage = "Email tối đa 100 ký tự.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [MaxLength(256, ErrorMessage = "Mật khẩu tối đa 256 ký tự.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Nhập lại mật khẩu là bắt buộc.")]
        [MaxLength(256, ErrorMessage = "Nhập lại mật khẩu tối đa 256 ký tự.")]
        [Compare("Password", ErrorMessage = "Mật khẩu nhập lại không khớp.")]
        public string ConfirmPassword { get; set; }

    }
}
