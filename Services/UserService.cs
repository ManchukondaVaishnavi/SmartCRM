using SmartCRM.Api.Helper;
using SmartCRM.Api.Data;
using SmartCRM.Api.Models;
using SmartCRM.Api.DtoModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace SmartCRM.Api.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;

        public UserService(AppDbContext context, IEmailService emailService,IConfiguration config)
        {
            _context = context;
            _emailService = emailService;
            _config = config;
        }

        // ✅ Step 1: Send OTP
        public async Task<ApiResponse<bool>> SendOtp(string email)
        {
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                return new ApiResponse<bool>(false, "Email already registered", false);
            }

            var otp = new Random().Next(100000, 999999).ToString();

            var userOtp = new UserOtp
            {
                Email = email,
                OtpCode = otp,
                Expiry = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false
            };

            _context.UserOtps.Add(userOtp);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
    email,
    "SmartCRM Verification Code",
    $"Your OTP is {otp}. It will expire in 5 minutes."
);

            return new ApiResponse<bool>(true, "OTP sent successfully", true);
        }

        // ✅ Step 1: Verify OTP
        public async Task<ApiResponse<bool>> VerifyOtp(string email, string otp)
        {
            var userOtp = await _context.UserOtps
                .Where(o => o.Email == email && !o.IsUsed && o.Expiry > DateTime.UtcNow)
                .OrderByDescending(o => o.Expiry)
                .FirstOrDefaultAsync();

            if (userOtp == null || userOtp.OtpCode != otp)
            {
                return new ApiResponse<bool>(false, "Invalid or expired OTP", false);
            }

            userOtp.IsUsed = true;
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "OTP verified successfully", true);
        }

        // ✅ Step 2: Register User (ONLY after OTP)
        public async Task<ApiResponse<User>> RegisterUser(RegisterDto dto)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (exists)
            {
                return new ApiResponse<User>(false, "User already exists", null);
            }

            // 🔥 IMPORTANT: Check OTP verified
            var verifiedOtp = await _context.UserOtps
                .AnyAsync(o => o.Email == dto.Email && o.IsUsed);

            if (!verifiedOtp)
            {
                return new ApiResponse<User>(false, "Email not verified via OTP", null);
            }

            var user = new User
            {
                Email = dto.Email,
                Username = dto.Username,
                PasswordHash = HashPassword(dto.Password),
                IsVerified = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new ApiResponse<User>(true, "User registered successfully", user);
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(jwtSettings["ExpiryMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<ApiResponse<string>> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return new ApiResponse<string>(false, "User not found", null);

            if (user.PasswordHash != HashPassword(dto.Password))
                return new ApiResponse<string>(false, "Invalid password", null);

            var token = GenerateJwtToken(user);

            return new ApiResponse<string>(true, "Login successful", token);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}