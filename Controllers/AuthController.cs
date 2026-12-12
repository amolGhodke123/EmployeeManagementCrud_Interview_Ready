using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmployeeManagement.Data.Interfaces;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Entities;
using EmployeeManagement.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUserRepository userRepository,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;
    }

    // POST: api/auth/register
    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Name, email, and password are required." });
        }

        if (!IsValidEmail(request.Email))
            return BadRequest(new { message = "Please provide a valid email address." });

        if (request.Password.Length < 8)
            return BadRequest(new { message = "Password must contain at least 8 characters." });

        try
        {
            string email = request.Email.Trim();
            if (_userRepository.GetByEmail(email) is not null)
                return Conflict(new { message = "An account with this email already exists." });

            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = PasswordHasher.Hash(request.Password)
                // Role remains the default "Employee". Do not accept a role from public registration.
            };

            int userId = _userRepository.Add(user);
            if (userId <= 0)
            {
                _logger.LogError("Register user stored procedure did not return a valid UserId.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "User registration could not be completed." });
            }

            return StatusCode(StatusCodes.Status201Created,
                new { userId, message = "Registration successful. Please log in." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while registering user.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during registration." });
        }
    }

    // POST: api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Email and password are required." });
        }

        try
        {
            var user = _userRepository.GetByEmail(request.Email.Trim());

            // Use the same response for unknown email and wrong password.
            if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            string token = GenerateJwtToken(user);
            return Ok(new AuthResponse { Token = token });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while logging in user.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during login." });
        }
    }

    private string GenerateJwtToken(User user)
    {
        string? key = _configuration["Jwt:Key"];
        string? issuer = _configuration["Jwt:Issuer"];
        string? audience = _configuration["Jwt:Audience"];
        int expiryMinutes = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out int minutes)
            ? minutes
            : 60;

        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Jwt:Key must be configured with at least 32 bytes.");

        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience must be configured.");

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new System.Net.Mail.MailAddress(email);
            return address.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
