using Microsoft.EntityFrameworkCore;
using TicketMangment.Models.Mdata;
using TicketMangment.Models.MData;

namespace TicketMangment.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Manaager> Manaager { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
    }
}