using System.ComponentModel.DataAnnotations;

namespace TicketMangment.Models.DTO
{
    public class CreateTicketDto
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public string Priority { get; set; } = "Low";
    }
}
