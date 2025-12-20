using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;
using WebApplication4.Data;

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

        // GET: api/Contributor
        [HttpGet]
        public IActionResult GetAll()
        {
            var contributors = _context.Contributors.ToList();
            return Ok(contributors);
        }

        // POST: api/Contributor
        [HttpPost]
        public IActionResult Create([FromBody] Contributor contributor)
        {
            if (contributor == null)
                return BadRequest();

            _context.Contributors.Add(contributor);
            _context.SaveChanges();

            return Ok(contributor);
        }
    }
}
