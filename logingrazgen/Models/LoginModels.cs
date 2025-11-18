namespace logingrazgen.Models
{
    public class LoginModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class OtpModel
    {
        public string Otp { get; set; } = string.Empty;
    }
}
