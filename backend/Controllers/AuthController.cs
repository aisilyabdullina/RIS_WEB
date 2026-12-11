using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using backend.Models;
namespace backend.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _hasher = new();
    public AuthController(AppDbContext db, IConfiguration configuration) { _db=db; _configuration=configuration; }

    public record LoginRequest(string Email, string Password);
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new ProblemDetails { Title="Укажите email и пароль", Status=400 });
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(x => x.Email.ToLower() == email);
        if (user is null || string.IsNullOrEmpty(user.PasswordHash) ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new ProblemDetails { Title="Неверный email или пароль", Status=401 });
        var keyText = _configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT__KEY");
        if (string.IsNullOrWhiteSpace(keyText) || Encoding.UTF8.GetByteCount(keyText) < 32)
            return StatusCode(500, new ProblemDetails { Title="JWT key is not configured (minimum 32 bytes)", Status=500 });
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var token = new JwtSecurityToken(issuer:"KontrOrder", audience:"KontrOrder.Client", claims:claims,
            expires:DateTime.UtcNow.AddHours(8), signingCredentials:credentials);
        return Ok(new { token=new JwtSecurityTokenHandler().WriteToken(token),
            user=new { id=user.Id, fullName=user.FullName, email=user.Email, role=user.Role } });
    }
}