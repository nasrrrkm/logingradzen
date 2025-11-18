using System.Threading.Tasks;
using logingrazgen.Models;

namespace logingrazgen.Services
{
    public interface IAuthService
    {
        Task<(bool success, string message, bool requiresOtp)> LoginAsync(string username, string password);
        Task<(bool success, string message)> VerifyOtpAsync(string username, string otp);
        User GetUserByUsername(string username);
        Task LogoutAsync();

    }
}
