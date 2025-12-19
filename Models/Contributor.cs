namespace WebApplication4.Models
{
    public class Contributor
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal HourlyRate { get; set; } = 750;
    }
}
