using System.ComponentModel.DataAnnotations;

namespace TicketMangment.Models.Mdata
{
    public class Ticket
    {
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public string Priority { get; set; } = "Low";

        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid? UserId { get; set; }

        public Guid? StaffId { get; set; }

        public Guid? ManagerId { get; set; }
    }
}
