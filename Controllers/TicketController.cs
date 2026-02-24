using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketMangment.Data;
using TicketMangment.Models.DTO;
using TicketMangment.Models.Mdata;

namespace TicketMangment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketController(AppDbContext context)
        {
            _context = context;
        }

        Guid GetCurrentUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        string GetCurrentUserRole() => User.FindFirstValue(ClaimTypes.Role)!;

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public IActionResult GetAll(string? priority = null, string? status = null)
        {
            var query = _context.Ticket.AsQueryable();

            if (!string.IsNullOrEmpty(priority))
                query = query.Where(t => t.Priority == priority);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound("Ticket not found");

            var userId = GetCurrentUserId();
            var role = GetCurrentUserRole();

            if (role == "Employee" && ticket.UserId != userId)
                return Forbid();

            if (role == "Staff" && ticket.StaffId != userId)
                return Forbid();

            return Ok(ticket);
        }

        [HttpGet("my")]
        [Authorize(Roles = "Employee")]
        public IActionResult GetMyTickets()
        {
            var userId = GetCurrentUserId();
            var tickets = _context.Ticket.Where(t => t.UserId == userId).ToList();
            return Ok(tickets);
        }

        [HttpGet("assigned")]
        [Authorize(Roles = "Staff")]
        public IActionResult GetAssignedTickets()
        {
            var staffId = GetCurrentUserId();
            var tickets = _context.Ticket.Where(t => t.StaffId == staffId).ToList();
            return Ok(tickets);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public IActionResult Create(CreateTicketDto dto)
        {
            var userId = GetCurrentUserId();

            var allowedPriorities = new[] { "Low", "Medium", "High" };
            if (!allowedPriorities.Contains(dto.Priority))
                return BadRequest("Priority must be Low, Medium, or High");

            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = "Open",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Ticket.Add(ticket);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }

        [HttpPut("{id}/assign")]
        [Authorize(Roles = "Manager")]
        public IActionResult AssignTicket(Guid id, AssignTicketDto dto)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound("Ticket not found");

            var staffUser = _context.Users.FirstOrDefault(u => u.Id == dto.StaffId && u.Role == "Staff");
            if (staffUser == null)
                return BadRequest("No Staff member found with this ID");

            ticket.StaffId = dto.StaffId;
            ticket.ManagerId = GetCurrentUserId();
            ticket.Status = "In Progress";

            _context.SaveChanges();

            return Ok(new { message = "Ticket assigned to staff successfully" });
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Staff,Manager")]
        public IActionResult UpdateStatus(Guid id, UpdateTicketStatusDto dto)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound("Ticket not found");

            var allowedStatuses = new[] { "Open", "In Progress", "Resolved", "Closed" };
            if (!allowedStatuses.Contains(dto.Status))
                return BadRequest("Status must be: Open, In Progress, Resolved, or Closed");

            var role = GetCurrentUserRole();
            var userId = GetCurrentUserId();

            if (role == "Staff" && ticket.StaffId != userId)
                return Forbid();

            ticket.Status = dto.Status;
            _context.SaveChanges();

            return Ok(new { message = "Ticket status updated", status = ticket.Status });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult Delete(Guid id)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound("Ticket not found");

            _context.Ticket.Remove(ticket);
            _context.SaveChanges();

            return Ok(new { message = "Ticket deleted successfully" });
        }
    }
}
