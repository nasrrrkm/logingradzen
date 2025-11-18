using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using logingrazgen.Models;

namespace logingrazgen.Services
{
    public class AuthService : IAuthService
    {
        private readonly List<User> _users = new()
        {
            new User { Username = "john", Password = "123", Email = "john@mail.com", IsOtpEnabled = false, StaticOtp = "", IsActive = true },
            new User { Username = "jane", Password = "456", Email = "jane@mail.com", IsOtpEnabled = true, StaticOtp = "7890", IsActive = true },
            new User { Username = "inactive", Password = "000", Email = "inactive@mail.com", IsOtpEnabled = false, StaticOtp = "", IsActive = false }
        };

        public User GetUserByUsername(string username) =>
            _users.FirstOrDefault(u => u.Username == username);

        public async Task<(bool success, string message, bool requiresOtp)> LoginAsync(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
                return (false, "❌ Invalid username or password", false);

            if (!user.IsActive)
                return (false, "⚠️ Account is inactive", false);

            if (user.IsOtpEnabled)
                return (true, "✅ OTP required", true);

            return (true, "✅ Login successful", false);
        }


        public async Task<(bool success, string message)> VerifyOtpAsync(string username, string otp)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return (false, "❌ User not found");

            if (user.StaticOtp == otp)
                return (true, "✅ OTP verified successfully");

            return (false, "❌ Invalid OTP");
        }
        public async Task LogoutAsync()
        {
            // لو بدك تعمل عملية تسجيل خروج فعلية (زي حذف session أو token)
            // ممكن تضيف منطق هنا لاحقًا
            await Task.Delay(10); // محاكاة عملية بسيطة

            Console.WriteLine("✅ User logged out successfully.");
        }

    }
}
