using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContributorController : ControllerBase
    {
        private readonly RadioStationDbContext _context;

        public ContributorController(RadioStationDbContext context)
        {
            _context = context;
        }

        // GET: api/contributor
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Contributors.ToList());
        }

        // POST: api/contributor
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Contributor contributor)
        {
            _context.Contributors.Add(contributor);
            _context.SaveChanges();
            return Ok(contributor);
        }
    }
}
