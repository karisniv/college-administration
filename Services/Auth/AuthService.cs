using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.DTO.Auth;
using CollegeAdministrationAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CollegeAdministrationAPI.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly CollegeDbContext _context;
        private readonly IPasswordHasher<AppUser> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            CollegeDbContext context,
            IPasswordHasher<AppUser> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<AuthResponseDTO> RegisterAsync(
            RegisterRequestDTO request)
        {
            string email = request.Email.Trim();

            bool emailExists = await _context.AppUsers
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());

            if (emailExists)
                throw new InvalidOperationException(
                    "Email is already registered.");

            bool usernameExists = await _context.AppUsers
                .AnyAsync(u => u.Username.ToLower() ==
                               request.Username.Trim().ToLower());

            if (usernameExists)
                throw new InvalidOperationException(
                    "Username is already taken.");

            var user = new AppUser
            {
                Username = request.Username.Trim(),
                Email = email
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user, request.Password);

            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

            return CreateAuthResponse(user);
        }

        public async Task<AuthResponseDTO> LoginAsync(
            LoginRequestDTO request)
        {
            string email = request.Email.Trim();

            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u =>
                    u.Email.ToLower() == email.ToLower());

            if (user == null)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            return CreateAuthResponse(user);
        }

        private AuthResponseDTO CreateAuthResponse(AppUser user)
        {
            string? key = _configuration["Jwt:SigningKey"];
            string? issuer = _configuration["Jwt:Issuer"];
            string? audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(key) ||
                Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException(
                    "JWT signing key must be configured with at least 32 bytes.");
            }

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT issuer and audience must be configured.");
            }

            int expiryMinutes = int.TryParse(
                _configuration["Jwt:ExpiryMinutes"], out int minutes)
                && minutes > 0 ? minutes : 30;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials);

            return new AuthResponseDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token)
            };
        }
    }
}