using Microsoft.EntityFrameworkCore;

namespace PlatformDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<ServicePlan> ServicePlans { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
