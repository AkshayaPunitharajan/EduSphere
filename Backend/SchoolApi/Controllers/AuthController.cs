using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private static readonly string[] Roles = { "Teacher", "Student" };
    private readonly IUserRepository _users;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserRepository users, IConfiguration config, ILogger<AuthController> logger)
    {
        _users = users; _config = config; _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto? dto)
    {
        if (dto is null) return BadRequest(new { message = "Request body is required." });
        if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest(new { message = "Name is required." });
        if (!Roles.Contains(dto.Designation)) return BadRequest(new { message = "Designation must be Teacher or Student." });
        if (!MailAddress.TryCreate(dto.Email, out _)) return BadRequest(new { message = "A valid email is required." });
        if (string.IsNullOrEmpty(dto.Password) || dto.Password.Length < 8) return BadRequest(new { message = "Password must be at least 8 characters." });
        if (dto.DateOfBirth >= DateTime.Today) return BadRequest(new { message = "Date of birth must be in the past." });

        try
        {
            if (await _users.GetByEmailAsync(dto.Email) != null) return Conflict(new { message = "Email already registered." });
            var id = await _users.CreateAsync(new User
            {
                Name = dto.Name.Trim(), DateOfBirth = dto.DateOfBirth, Designation = dto.Designation,
                Email = dto.Email.Trim().ToLowerInvariant(), PasswordHash = PasswordHasher.Hash(dto.Password)
            });
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (SqlException ex) { _logger.LogError(ex, "Register failed"); return StatusCode(500, new { message = "A database error occurred." }); }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto? dto)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrEmpty(dto.Password))
            return BadRequest(new { message = "Email and password are required." });
        try
        {
            var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
            if (user is null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });   // same message: no user enumeration
            return Ok(CreateToken(user));
        }
        catch (SqlException ex) { _logger.LogError(ex, "Login failed"); return StatusCode(500, new { message = "A database error occurred." }); }
    }

    private LoginResponse CreateToken(User user)
    {
        var jwt = _config.GetSection("Jwt");
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiryMinutes"] ?? "60"));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("name", user.Name),
            new Claim("role", user.Designation),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), user.Name, user.Designation, expires);
    }
}
