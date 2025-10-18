using Microsoft.EntityFrameworkCore;

namespace HomecareApp.Models
{
    public class HomecareDbContext : DbContext
    {
        public HomecareDbContext(DbContextOptions<HomecareDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        
        public DbSet<AvailableDay> AvailableDays { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}