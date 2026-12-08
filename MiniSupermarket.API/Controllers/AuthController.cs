using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IWebHostEnvironment environment, SigningCredentials signingCredentials) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto request)
    {
        // Tài khoản mẫu của bài thực hành chỉ dùng trong Development.
        var role = request.Username switch
        {
            "admin" => "Admin",
            "cashier" => "Cashier",
            _ => null
        };

        if (!environment.IsDevelopment() || role is null || request.Password != "123456")
        {
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
        }

        var token = new JwtSecurityToken(
            issuer: "MiniSupermarket.API",
            audience: "MiniSupermarket.Client",
            claims:
            [
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, role)
            ],
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: signingCredentials);

        return Ok(new { success = true, token = new JwtSecurityTokenHandler().WriteToken(token), role });
    }
}

public sealed class LoginRequestDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
