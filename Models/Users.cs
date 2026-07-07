using System.ComponentModel.DataAnnotations;

namespace API_CRAFTISTIC.Models
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        public string username { get; set; }
        public string fullname { get; set; }
        public string email { get; set; }
        public string token { get; set; }
        public string role { get; set; }
        public string password { get; set; }
        public string refreshToken { get; set; }
        public DateTime refreshTokenExpiryTime { get; set; }
        public string? resetPasswordToken { get; set; }
        public DateTime resetPasswordTime { get; set; }
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public bool IsEmailVerified { get; set; } = false;
        public string? EmailVerificationCode { get; set; }
        public DateTime? EmailVerificationCodeExpiry { get; set; }
        public DateTime? LastOtpResentAt { get; set; }
    }
}
