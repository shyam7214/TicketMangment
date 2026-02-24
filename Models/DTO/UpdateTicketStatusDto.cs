using System.ComponentModel.DataAnnotations;

namespace TicketMangment.Models.DTO
{
    public class UpdateTicketStatusDto
    {
        [Required]
        public string Status { get; set; } = null!;
    }
}
