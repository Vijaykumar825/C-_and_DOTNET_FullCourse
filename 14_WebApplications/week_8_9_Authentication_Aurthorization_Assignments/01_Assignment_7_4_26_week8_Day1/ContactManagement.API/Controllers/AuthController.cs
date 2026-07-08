using ContactManagement.API.Exceptions;
using ContactManagement.API.Models;
using ContactManagement.DAL.Models;
using ContactManagement.DAL.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ContactManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthRepository authRepo, IConfiguration configuration, ILogger<AuthController> logger)
        {
            _authRepo = authRepo;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var existingUser = await _authRepo.GetUserByUsernameAsync(model.Username);
            if (existingUser != null)
            {
                throw new UserAlreadyExistsException(model.Username);
            }

            // In a real application, you'd hash the password here using something like BCrypt or ASP.NET Identity.
            // For simplicity in this hands-on, we'll store it as is (though not recommended for real apps).
            var user = new User
            {
                Username = model.Username,
                PasswordHash = model.Password, // Simplified for this task
                Role = model.Role
            };

            await _authRepo.RegisterUserAsync(user);

            _logger.LogInformation($"User '{model.Username}' registered with role '{model.Role}'.");

            return Ok(new { message = "Registration successful" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _authRepo.GetUserByUsernameAsync(model.Username);

            // Simple validation: Username and Password match.
            if (user == null || user.PasswordHash != model.Password)
            {
                 throw new UnauthorizedException("Invalid username or password.");
            }

            _logger.LogInformation($"User '{model.Username}' logged in.");

            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2), // Expiration time
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
