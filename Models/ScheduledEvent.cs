using WebApplication4.Models;

namespace WebApplication4.Models
{
    public class ScheduledEvent
    {
        public int Id { get; set; }

        public DateTime StartTime { get; set; }
        public int DurationHours { get; set; }

        // Foreign key
        public int ContributorId { get; set; }

        // Navigation property
        public Contributor Contributor { get; set; } = null!;
    }
}
