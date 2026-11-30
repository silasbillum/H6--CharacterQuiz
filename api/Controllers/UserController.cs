
using Microsoft.AspNetCore.Mvc;
using api.Models;
using api.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;
    private readonly IConfiguration _configuration;

    public UserController(
        UserService userService,
        IConfiguration configuration)
    {
        _userService = userService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public IActionResult Login(
        [FromQuery] string username,
        [FromQuery] string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return BadRequest("Username and password are required.");
        }

        var user = _userService.Authenticate(username.Trim(), password);

        if (user == null)
            return Unauthorized("Invalid username or password.");

        return Ok(new UserResponse(
            user.Id,
            user.Username,
            user.CreatedAt,
            CreateToken(user)));
    }

    [HttpPost("register")]
    public IActionResult Register(
        [FromQuery] string username,
        [FromQuery] string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return BadRequest("Username and password are required.");
        }

        var user = _userService.Register(username.Trim(), password);

        if (user == null)
            return Conflict("Username already exists.");

        return Ok(new UserResponse(
            user.Id,
            user.Username,
            user.CreatedAt,
            CreateToken(user)));
    }

    private string CreateToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"]!);

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(
                ClaimTypes.Name,
                user.Username)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "CharacterQuizApi",
            audience: "CharacterQuizFrontend",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private sealed record UserResponse(
        int Id,
        string Username,
        DateTime CreatedAt,
        string Token);
}
