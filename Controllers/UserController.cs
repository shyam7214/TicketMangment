using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketMangment.Data;
using TicketMangment.Models.Mdata;

namespace TicketMangment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.Phone,
                user.Address,
                user.City,
                user.Role,
                user.IsActive
            });
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public IActionResult GetAll()
        {
            var users = _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.Phone,
                    u.Address,
                    u.City,
                    u.Role,
                    u.IsActive
                }).ToList();

            return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult GetById(Guid id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.Phone,
                user.Address,
                user.City,
                user.Role,
                user.IsActive
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult Update(Guid id, User updatedUser)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            var allowedRoles = new[] { "Employee", "Staff", "Manager" };
            if (!allowedRoles.Contains(updatedUser.Role))
                return BadRequest("Role must be Employee, Staff, or Manager");

            user.Username = updatedUser.Username;
            user.Email = updatedUser.Email;
            user.Phone = updatedUser.Phone;
            user.Address = updatedUser.Address;
            user.City = updatedUser.City;
            user.IsActive = updatedUser.IsActive;
            user.Role = updatedUser.Role;

            _context.SaveChanges();

            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult Delete(Guid id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { message = "User deleted successfully" });
        }

        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "Manager")]
        public IActionResult Deactivate(Guid id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.IsActive = false;
            _context.SaveChanges();

            return Ok(new { message = "User deactivated" });
        }

        [HttpPatch("{id}/activate")]
        [Authorize(Roles = "Manager")]
        public IActionResult Activate(Guid id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.IsActive = true;
            _context.SaveChanges();

            return Ok(new { message = "User activated" });
        }
    }
}