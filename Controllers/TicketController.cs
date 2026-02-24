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

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public IActionResult GetAll()
        {
            var tickets = _context.Ticket.ToList();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpGet("my")]
        [Authorize(Roles = "Employee")]
        public IActionResult GetMyTickets()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tickets = _context.Ticket.Where(t => t.UserId == userId).ToList();
            return Ok(tickets);
        }

        [HttpGet("assigned")]
        [Authorize(Roles = "Staff")]
        public IActionResult GetAssignedTickets()
        {
            var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tickets = _context.Ticket.Where(t => t.StaffId == staffId).ToList();
            return Ok(tickets);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public IActionResult Create(CreateTicketDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = false,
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
                return BadRequest("Staff member not found");

            ticket.StaffId = dto.StaffId;
            _context.SaveChanges();

            return Ok(new { message = "Ticket assigned successfully" });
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

            ticket.Status = dto.Status == "Closed" || dto.Status == "Resolved";
            _context.SaveChanges();

            return Ok(new { message = "Status updated", status = dto.Status });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult Delete(Guid id)
        {
            var ticket = _context.Ticket.Find(id);
            if (ticket == null) return NotFound();

            _context.Ticket.Remove(ticket);
            _context.SaveChanges();

            return Ok(new { message = "Ticket deleted" });
        }
    }
}
