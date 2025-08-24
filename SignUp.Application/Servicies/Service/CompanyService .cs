using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SignUp.Api.DTOs;
using SignUp.Application.Servicies.IService;
using SignUp.Domain.Entities;
using SignUp.Domain.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace SignUp.Application.Servicies.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Company> _passwordHasher = new PasswordHasher<Company>();

        public CompanyService(
            ICompanyRepository companyRepository,
            IOtpRepository otpRepository,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _companyRepository = companyRepository;
            _otpRepository = otpRepository;
            _env = env;
            _configuration = configuration;
        }

        public async Task<(bool Succeeded, string Message, string Otp)> RegisterCompanyAsync(CompanyRegistrationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ArabicName) ||
                string.IsNullOrWhiteSpace(dto.EnglishName) ||
                string.IsNullOrWhiteSpace(dto.Email))
            {
                return (false, "Required fields cannot be empty.", null);
            }

            if (!IsValidEmail(dto.Email))
            {
                return (false, "Invalid email format.", null);
            }

            if (await _companyRepository.EmailExistsAsync(dto.Email))
            {
                return (false, "Email is already registered.", null);
            }

            string logoPath = null;
            if (dto.Logo != null)
            {
                logoPath = await SaveLogoAsync(dto.Logo);
            }

            var user = new Company
            {
                Id = Guid.NewGuid().ToString(),
                companyArabicName = dto.ArabicName,
                companyEnglishName = dto.EnglishName,
                emailAddress = dto.Email,
                phoneNumber = dto.PhoneNumber,
                websiteURL = dto.WebsiteUrl,
                companyLogo = logoPath
            };

            await _companyRepository.CreateAsync(user);

            string otp = GenerateOtp();
            var otpRecord = new OtpRecord
            {
                Email = dto.Email,
                Otp = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(15)
            };

            await _otpRepository.CreateAsync(otpRecord);
            await SendEmailAsync(dto.Email, "Your OTP Code", $"Your OTP is: {otp}");

            return (true, "Registration successful. Please verify your email with the OTP.", otp);
        }

        public async Task<(bool Succeeded, string Message)> VerifyOtpAsync(OtpVerificationDto dto)
        {
            var otpRecord = await _otpRepository.GetValidOtpRecordAsync(dto.Email, dto.Otp);

            if (otpRecord == null)
            {
                return (false, "Invalid or expired OTP.");
            }

            return (true, "OTP verified successfully.");
        }


        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using (var client = new SmtpClient("smtp.gmail.com", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("test777757777@gmail.com", "uejw afvj zuig preo");

                var mailMessage = new MailMessage("test777757777@gmail.com", toEmail, subject, body);
                await client.SendMailAsync(mailMessage);
            }
        }

        public async Task<(bool Succeeded, string Message)> SetPasswordAsync(SetPasswordDto dto)
        {
            if (dto.Password != dto.ConfirmPassword)
            {
                return (false, "Passwords do not match.");
            }

            if (!IsValidPassword(dto.Password))
            {
                return (false, "Password must be at least 6 characters and contain at least one uppercase letter, one number, and one special character.");
            }

            var otpRecord = await _otpRepository.GetValidOtpRecordAsync(dto.Email, dto.Otp);
            if (otpRecord == null)
            {
                return (false, "Invalid or expired OTP.");
            }

            await SendEmailAsync(dto.Email, "Your OTP Code", $"Your OTP is: {otpRecord}");

            string passwordHash = _passwordHasher.HashPassword(
    new Company { emailAddress = dto.Email },
    dto.Password
);
            await _companyRepository.UpdatePasswordAsync(dto.Email, passwordHash);

            bool updated = await _companyRepository.UpdatePasswordAsync(dto.Email, passwordHash);
            if (!updated)
            {
                return (false, "Failed to set password. Company not found.");
            }

            await _otpRepository.MarkAsUsedAsync(otpRecord.Id);

            return (true, "Password set successfully. You can now log in.");
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = await _companyRepository.GetByEmailAsync(dto.Email);



            if (user == null)
            {
                Console.WriteLine(" User not found for email: " + dto.Email);
            }
            else
            {
                Console.WriteLine(" User found: " + user.emailAddress);
            }




            if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            {
                return new AuthResultDto
                {
                    Succeeded = false,
                    Message = "Invalid email or password."
                };
                
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            bool passwordValid = verificationResult != PasswordVerificationResult.Failed;
            if (!passwordValid)
            {
                return new AuthResultDto
                {
                    Succeeded = false,
                    Message = "Invalid email or password."
                };
            }

            var token = GenerateJwtToken(user);

            return new AuthResultDto
            {
                Succeeded = true,
                Token = token,
                Company = new CompanyResponseDto
                {
                    Id = user.Id,
                    ArabicName = user.companyArabicName,
                    EnglishName = user.companyEnglishName,
                    Email = user.emailAddress,
                    PhoneNumber = user.phoneNumber,
                    WebsiteUrl = user.websiteURL,
                    LogoUrl = GetLogoUrl(user.companyLogo)
                },
                Message = "Login successful."
            };
        }

        #region Helper Methods

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return false;

            var hasUpperCase = new Regex(@"[A-Z]+").IsMatch(password);
            var hasNumber = new Regex(@"[0-9]+").IsMatch(password);
            var hasSpecialChar = new Regex(@"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]+").IsMatch(password);

            return hasUpperCase && hasNumber && hasSpecialChar;
        }

        private string GenerateOtp()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private async Task<string> SaveLogoAsync(IFormFile logo)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logos");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(logo.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logo.CopyToAsync(stream);
            }

            return $"/logos/{fileName}";
        }

        private string GetLogoUrl(string logoPath)
        {
            if (string.IsNullOrEmpty(logoPath))
                return null;

            return $"/{logoPath}";
        }

        private string GenerateJwtToken(Company user)
        {
            var jwtKey = _configuration["JwtConfig:Secret"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException("JWT Secret is not configured. Please check application settings.");
            }

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.emailAddress),
        new Claim("CompanyName", user.companyEnglishName)
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var issuer = _configuration["JwtConfig:Issuer"] ?? "DefaultIssuer";
            var audience = _configuration["JwtConfig:Audience"] ?? "DefaultAudience";

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion
    }
}
