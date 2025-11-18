namespace logingrazgen.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsOtpEnabled { get; set; }
        public string StaticOtp { get; set; }
        public bool IsActive { get; set; }
    }
}
