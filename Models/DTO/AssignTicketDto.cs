using System.ComponentModel.DataAnnotations;

namespace TicketMangment.Models.DTO
{
    public class AssignTicketDto
    {
        [Required]
        public Guid StaffId { get; set; }
    }
}
