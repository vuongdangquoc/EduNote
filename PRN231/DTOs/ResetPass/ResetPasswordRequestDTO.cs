namespace PRN231.DTOs.ResetPass
{
    public class ResetPasswordRequestDTO
    {
        public string Token { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }
}
