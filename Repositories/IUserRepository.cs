using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;

namespace API_CRAFTISTIC.Repositories
{
    public interface IUserRepository
    {
        Task <string> RegisterAsync(Users userObj);

        Task<TokenAPIDto> AuthenticateAsync(string username, string password);

        Task<List<UserDto>> GetUsersAsync();
        Task<object> GetRefreshToken(TokenAPIDto tokenAPIDto);

        Task<Users> GetUserByEmailAsync(string email);
        Task UpdateUserAsync(Users user);
        public string getUserMail();

        Task<TokenAPIDto> VerifyEmailOtpAsync(string email, string code);
        Task<string> ResendVerificationCodeAsync(string email);
        Task<bool> UpdateRole(int userId, string role);
        Task ContactUseAsync(ContactMessageDto message);
    }
}
