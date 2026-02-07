using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using MyProject.DTOs;
using MyProject.Models;
using BCrypt.Net;
using MyProject.Services;

namespace MyProject.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;  
        private readonly IConfiguration _configuration;
        public AuthController(AppDbContext context, JwtService jwtService, IConfiguration configuration)
        {
            _context = context;
            _jwtService = jwtService;
            _configuration = configuration;
        }


        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Email and password are required.");
            }

            // Check if email already exists
            bool userExists = await _context.Users
                .AnyAsync(u => u.Email == dto.Email);

            if (userExists)
            {
                return BadRequest("Email is already registered.");
            }

            // Create user
            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(r => r.Name == "User");

            if (userRole != null)
            {
                var userRoleMap = new UserRoleMap
                {
                    UserId = user.Id,
                    RoleId = userRole.Id
                };

                _context.UserRoleMaps.Add(userRoleMap);
                await _context.SaveChangesAsync();
            }

            await CreateDefaultDataForUser(user.Id);

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))  
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token = token,
                user = new
                {
                    user.Id,
                    user.Email
                }
            });
        }

        // Creates starter accounts & categories for new users
        private async Task CreateDefaultDataForUser(int userId)
        {
            var defaultAccount = new Account
            {
                Name = "Cash",
                Balance = 0,
                UserId = userId
            };

            var defaultCategories = new List<Category>
            {
                new Category { Name = "Food", Type = "Expenses", UserId = userId },
                new Category { Name = "Transport", Type = "Expenses", UserId = userId },
                new Category { Name = "Salary", Type = "Income", UserId = userId },
                new Category { Name = "Allowance", Type = "Income", UserId = userId }
            };

            _context.Accounts.Add(defaultAccount);
            _context.Categories.AddRange(defaultCategories);

            await _context.SaveChangesAsync();


        }
    }
}
