using Microsoft.AspNetCore.Mvc;
using TicketMangment.Data;
using TicketMangment.Models.DTO;
using TicketMangment.Models.Mdata;
using TicketMangment.Services;

namespace TicketMangment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            bool emailExists = _context.Users.Any(u => u.Email == dto.Email);
            if (emailExists)
                return BadRequest("Email already registered");

            var allowedRoles = new[] { "Employee", "Staff", "Manager" };
            if (!allowedRoles.Contains(dto.Role))
                return BadRequest("Role must be Employee, Staff, or Manager");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                City = dto.City,
                Role = dto.Role,
                IsActive = true
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "Registered successfully", userId = user.Id });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized("Invalid email or password");

            if (!user.IsActive)
                return Unauthorized("Account is inactive");

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                userId = user.Id,
                username = user.Username,
                role = user.Role
            });
        }
    }
}
