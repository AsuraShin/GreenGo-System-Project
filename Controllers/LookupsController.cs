using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LookupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var list = await _context.Categories.Select(c => new { c.CategoryId, c.CategoryName }).ToListAsync();
            return Ok(list);
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            
            var list = await _context.Locations.Select(l => new { l.LocationId, l.CityName }).ToListAsync();
            return Ok(list);
        }
    }
}