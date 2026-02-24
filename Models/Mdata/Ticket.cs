namespace TicketMangment.Models.Mdata
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Priority { get; set; } = "Low";
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? UserId { get; set; }
        public Guid? StaffId { get; set; }
        public Guid ManagerId { get; set; }
    }
}
