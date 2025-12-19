using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;
using WebApplication4.Identity;

namespace WebApplication4.Data
{
    public class RadioStationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Contributor> Contributors => Set<Contributor>();
        public DbSet<ScheduledEvent> ScheduledEvents => Set<ScheduledEvent>();
        public DbSet<PaymentRecord> PaymentRecords => Set<PaymentRecord>();

        public RadioStationDbContext(DbContextOptions<RadioStationDbContext> options)
            : base(options)
        {
        }
    }
}
