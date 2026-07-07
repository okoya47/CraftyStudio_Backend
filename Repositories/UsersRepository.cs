using System.Text.RegularExpressions;
using System.Text;
using API_CRAFTISTIC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using API_CRAFTISTIC.DBContext;
using Microsoft.EntityFrameworkCore;
using API_CRAFTISTIC.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using API_CRAFTISTIC.Models.DTO;
using System.Security.Cryptography;
using API_CRAFTISTIC.UtilityService;

namespace API_CRAFTISTIC.Repositories
{
    public class UsersRepository : IUserRepository
    {
        private readonly craftisticDB _appDbContext;
        // private readonly PasswordHasher<Users> _passwordHasher;
        private static string _userMail;

        private readonly IEmailService _emailService;

        private readonly IConfiguration _configuration;

        public UsersRepository(craftisticDB appDbContext, IConfiguration configuration, IEmailService emailService)
        {
            this._appDbContext = appDbContext;
            _configuration = configuration;
            _emailService = emailService;
            // _passwordHasher = new PasswordHasher<Users>();
        }

        public async Task<string> RegisterAsync(Users userObj)
        {
            if (userObj == null)
                throw new ArgumentNullException(nameof(userObj), "User object cannot be null.");

            if (await CheckEmailExistAsync(userObj.email))
            {
                return "Email Already exists!";
            }

            if (await CheckUserNameExistAsync(userObj.username))
            {
                return "Username Already exists!";
            }

            userObj.token = "";
            userObj.role = "user";
            userObj.password = passwordHasher.HashPassword(userObj.password);
            userObj.IsEmailVerified = false;

            var code = new Random().Next(100000, 999999).ToString("D6");
            userObj.EmailVerificationCode = code;
            userObj.EmailVerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);

            await _appDbContext.users.AddAsync(userObj);
            await _appDbContext.SaveChangesAsync();

            // Send OTP Email using your existing EmailModel
            var emailModel = new EmailModel(
                to: userObj.email,
                subject: "Your Crafty Studio Verification Code",
                content: EmailBody.VerificationCodeBody(userObj.fullname ?? userObj.username, code)
            );

            await _emailService.SendEmailAsync(emailModel);

            return "Verification code sent to your email!";
        }

        public async Task<TokenAPIDto> AuthenticateAsync(string email, string password)
        {
            var user = await _appDbContext.users.FirstOrDefaultAsync(u => u.email == email);
            
            // Handle "User not found" scenario
            if (user == null)
                return new TokenAPIDto{ Message = "User not found."};

            if (!user.IsEmailVerified)
                return new TokenAPIDto { Message = "Please verify your email first. Check your inbox for the verification code." };

            // Verify password
            if (!(passwordHasher.verifiedPassword(password, user.password)))
            {
                return new TokenAPIDto
                {
                    Message = "Invalid credentials."
                };
            }

            // Generate tokens
            var newAccessToken = CreateJwt(user);
            var newRefreshToken = GenerateRefreshToken();

            // Assign tokens to user
            user.token = newAccessToken;
            user.refreshToken = newRefreshToken;

            await _appDbContext.SaveChangesAsync();

            // Return TokenAPIDto with tokens and success message
            return new TokenAPIDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                Message = "Authentication successful."
            };
        }
        
        public string getUserMail()
        {
            return _userMail;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var result = await _appDbContext.users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.fullname,
                    Role = u.role,
                    PendingOrder = _appDbContext.Orders.Where(o => o.Email == u.email).Count() //u.Orders.Count(o => o.Email == u.email)
                })
                .ToListAsync();

            return result;
        }

        public async Task<Users> GetUserByEmailAsync(string email)
        {
            return await _appDbContext.users.FirstOrDefaultAsync(x => x.email == email);
        }

        public async Task UpdateUserAsync(Users user)
        {
            _appDbContext.Entry(user).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        private string GenerateRefreshToken()
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Convert.ToBase64String(tokenBytes);

            var tokenInUser = _appDbContext.users
                .Any(x => x.refreshToken == refreshToken);

            if (tokenInUser)
            {
                return GenerateRefreshToken();
            }

            return refreshToken;
        }
        private string CreateJwt(Users user)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("secret_bdaksbasbaksbajsbaa_asansasnalsnaksna");
            // var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

            var identity = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Role, user.role),
                new Claim(ClaimTypes.Name, user.username),
                new Claim(ClaimTypes.Email, user.email),
            });

            var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = identity,
                Expires = DateTime.UtcNow.AddDays(1), // Updated expiration time to 1 hour
                SigningCredentials = credentials
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }


        public async Task<object> GetRefreshToken(TokenAPIDto tokenAPIDto)
        {
            if (tokenAPIDto == null)
            {
                return Task.FromResult("Invalid client request");
            }


            var accessToken = tokenAPIDto.AccessToken;
            var refreshToken = tokenAPIDto.RefreshToken;

            var principal = GetPrincipalFromExpiredToken(accessToken);

            if (principal?.Identity?.Name == null)
            {
                return "Invalid token or unauthenticated user";
            }

            var username = principal.Identity.Name;

            var user = _appDbContext.users.FirstOrDefault(x => x.username == username);

            if (user == null || user.refreshToken != refreshToken || user.refreshTokenExpiryTime <= DateTime.Now)
            {
                return Task.FromResult("Invalid refresh token");
            }

            var newAccessToken = CreateJwt(user);
            var newRefreshToken = GenerateRefreshToken();

            user.refreshToken = newRefreshToken;

            await _appDbContext.SaveChangesAsync();

            return new TokenAPIDto()
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
            };
        }

        // Inside UsersRepository class
        public async Task<TokenAPIDto> VerifyEmailOtpAsync(string email, string code)
        {
            var user = await _appDbContext.users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null)
                return new TokenAPIDto { Message = "User not found" };

            if (user.IsEmailVerified)
                return new TokenAPIDto { Message = "Email already verified" };

            if (user.EmailVerificationCode != code)
                return new TokenAPIDto { Message = "Invalid verification code" };

            if (user.EmailVerificationCodeExpiry <= DateTime.UtcNow)
                return new TokenAPIDto { Message = "Verification code has expired" };

            // Success: Verify user and generate tokens
            user.IsEmailVerified = true;
            user.EmailVerificationCode = null;
            user.EmailVerificationCodeExpiry = null;

            var accessToken = CreateJwt(user);
            var refreshToken = GenerateRefreshToken();

            user.token = accessToken;
            user.refreshToken = refreshToken;
            user.refreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // Optional: set expiry

            await _appDbContext.SaveChangesAsync();

            return new TokenAPIDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Message = "Account verified successfully! Welcome to Crafty Studio"
            };
        }

        // Inside UsersRepository class
        public async Task<string> ResendVerificationCodeAsync(string email)
        {
            var user = await _appDbContext.users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null)
                return "User not found";

            if (user.IsEmailVerified)
                return "Email already verified";

            // Rate limiting: max 1 resend per 60 seconds
            if (user.LastOtpResentAt.HasValue &&
                DateTime.UtcNow < user.LastOtpResentAt.Value.AddSeconds(60))
            {
                var waitSeconds = (int)(user.LastOtpResentAt.Value.AddSeconds(60) - DateTime.UtcNow).TotalSeconds;
                return $"Please wait {waitSeconds}s before requesting again";
            }

            // Generate new 6-digit code
            var newCode = new Random().Next(100000, 999999).ToString("D6");

            user.EmailVerificationCode = newCode;
            user.EmailVerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
            user.LastOtpResentAt = DateTime.UtcNow;

            await _appDbContext.SaveChangesAsync();

            // Send email using your existing system
            var emailModel = new EmailModel(
                to: user.email,
                subject: "Your New Verification Code - Crafty Studio",
                content: EmailBody.VerificationCodeBody(user.fullname ?? user.username, newCode)
            );

            await _emailService.SendEmailAsync(emailModel);

            return "New verification code sent successfully!";
        }
        private ClaimsPrincipal GetPrincipalFromExpiredToken(string expiredToken)
        {
            var key = Encoding.UTF8.GetBytes("secret_bdaksbasbaksbajsbaa_asansasnalsnaksna");
            // var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = (new SymmetricSecurityKey(key)),
                ValidateLifetime = false,
            };

            var tokenHander = new JwtSecurityTokenHandler();
            SecurityToken securityToken;

            try
            {
                var principal = tokenHander.ValidateToken(expiredToken, tokenValidationParameters, out securityToken);

                var jwtSecurityToken = securityToken as JwtSecurityToken;

                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token algorithm.");
                }

                return principal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private async Task<bool> CheckUserNameExistAsync(string userName)
        {
            return await _appDbContext.users.AnyAsync(x => x.username == userName);
        }

        private async Task<bool> CheckEmailExistAsync(string email)
        {
            return await _appDbContext.users.AnyAsync(x => x.email == email);
        }

        public async Task<bool> UpdateRole(int userId, string role)
        {
            var user = await _appDbContext.users.FirstOrDefaultAsync(u=> u.Id == userId);

            if (user == null) return false;
            
            user.role = role;
            _appDbContext.users.Update(user);
             return true;
        }

        public async Task ContactUseAsync(ContactMessageDto message)
        {
            var admins = await _appDbContext.users.Where(x => x.role == "Admin" ).ToListAsync();

            foreach (var admin in admins)
            {
                // Send email using your existing system
                var emailModel = new EmailModel(
                    to: admin.email,
                    subject: "Customer Contact Us Message",
                    content: EmailBody.AdminContactMessageBody(message)
                );

                await _emailService.SendEmailAsync(emailModel);
            }
        }
    }
}
