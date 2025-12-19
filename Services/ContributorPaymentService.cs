using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Services
{
    public class ContributorPaymentService
    {
        private readonly RadioStationDbContext _context;

        public ContributorPaymentService(RadioStationDbContext context)
        {
            _context = context;
        }

        public decimal CalculatePayment(int contributorId, int hours)
        {
            decimal basePay = (750 * hours) + 300;
            decimal vat = basePay * 0.25m;
            return basePay + vat;
        }
    }
}
