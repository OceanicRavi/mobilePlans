using Microsoft.EntityFrameworkCore;
using TwoDegrees.MobilePlans.API.Models;

namespace TwoDegrees.MobilePlans.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<MobilePlan> MobilePlans { get; set; }
    }
}
