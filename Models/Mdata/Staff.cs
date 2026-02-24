using TicketMangment.Models.Mdata;

namespace TicketMangment.Models.MData
{
    public class Staff
    {
        public Guid Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string Address { get; set; }
        public required string City { get; set; }

        



    }
}
