using BlogSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BlogSite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly BlogContext _blogContext;
        public UserController(BlogContext blogContext)
        {
            _blogContext = blogContext;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(User model)
        {
            if (_blogContext.Users == null)
                return Problem("Entity set 'Users' is null.");

            // Validate Required Fields
            if (string.IsNullOrEmpty(model.UserName) ||
                string.IsNullOrEmpty(model.Email) ||
                string.IsNullOrEmpty(model.Password))
            {
                return BadRequest("All fields are mandatory");
            }

            // Validate Email
            if (!model.Email.Contains("@") || !model.Email.EndsWith(".com"))
            {
                return BadRequest("Invalid Email format");
            }

            // Validate Password
            if (model.Password.Length < 8 ||
                !model.Password.Any(char.IsLetter) ||
                !model.Password.Any(char.IsDigit))
            {
                return BadRequest("Password must be alphanumeric and at least 8 characters");
            }

            // Check if email already exists
            var existingUser = await _blogContext.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (existingUser != null)
                return BadRequest("User already exists");

            // Hash Password
            model.Password = BCrypt.Net.BCrypt.HashPassword(model.Password);
            model.CreatedAt = DateTime.UtcNow;

            _blogContext.Users.Add(model);
            await _blogContext.SaveChangesAsync();

            return Ok("User Registered Successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _blogContext.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return Unauthorized("Invalid Email or Password");

            // Verify Password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isPasswordValid)
                return Unauthorized("Invalid Email or Password");

            // Generate JWT Token
            var token = GenerateJwtToken(user);

            return Ok(new
            {
                Token = token,
                UserName = user.UserName
            });
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("ThisIsMySuperSecretKeyForJwtAuthentication123456"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
