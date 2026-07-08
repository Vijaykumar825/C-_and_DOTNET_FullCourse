using EMS.API.Data;
using EMS.API.DTOs;
using EMS.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EMS.API.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<AuthResponseDto> RegisterAsync(AuthRequestDto request)
        {
            var exists = await _context.AppUsers.AnyAsync(u => u.Username.ToLower() == request.Username.ToLower());
            if (exists)
            {
                return new AuthResponseDto { Success = false, Message = "Username already exists." };
            }

            var role = string.IsNullOrEmpty(request.Role) ? "User" : request.Role;
            if (role != "Admin" && role != "User")
            {
                role = "User";
            }

            var user = new AppUser
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponseDto { Success = true, Message = "Registration successful" };
        }

        public async Task<AuthResponseDto> LoginAsync(AuthRequestDto request)
        {
            var user = await _context.AppUsers.SingleOrDefaultAsync(u => u.Username.ToLower() == request.Username.ToLower());
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return new AuthResponseDto { Success = false, Message = "Invalid credentials" };
            }

            var token = GenerateToken(user);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                Username = user.Username,
                Role = user.Role,
                Token = token
            };
        }

        public string GenerateToken(AppUser user)
        {
            // 1. Define what data (Claims) to embed in the token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            // 2. Get the secret key to sign the token

            var jwtKey = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32)
            {
                jwtKey = "YourSuperSecretKey_Min32Chars_ChangeThis!"; 
            }

            // 3. Create a Security Key object  
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            // 4. Create Signing Credentials (Algorithm + Key)
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var hoursStr = _config["Jwt:ExpiryHours"];
            double hours = double.TryParse(hoursStr, out var d) ? d : 8;

            // 5. Create the Token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(hours),
                signingCredentials: creds
            );

            // 6. Return the token as a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
