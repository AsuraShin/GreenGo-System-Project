using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TipsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Tips
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tip>>> GetTips([FromQuery] string? category = null)
        {
            var query = _context.Tips.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(t => t.Category == category);
            }

            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        // GET: api/Tips/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tip>> GetTip(int id)
        {
            var tip = await _context.Tips.FindAsync(id);

            if (tip == null)
            {
                return NotFound(new { message = "Tip not found" });
            }

            return tip;
        }

        // GET: api/Tips/random
        [HttpGet("random")]
        public async Task<ActionResult<Tip>> GetRandomTip()
        {
            var count = await _context.Tips.CountAsync();
            if (count == 0)
            {
                return NotFound(new { message = "No tips available" });
            }

            var random = new Random();
            var skip = random.Next(0, count);
            var tip = await _context.Tips.Skip(skip).FirstOrDefaultAsync();

            return tip;
        }

        // POST: api/Tips
        [HttpPost]
        public async Task<ActionResult<Tip>> CreateTip(Tip tip)
        {
            _context.Tips.Add(tip);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTip), new { id = tip.TipId }, tip);
        }

        // PUT: api/Tips/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTip(int id, Tip tip)
        {
            if (id != tip.TipId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(tip).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Tips/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTip(int id)
        {
            var tip = await _context.Tips.FindAsync(id);
            if (tip == null)
            {
                return NotFound(new { message = "Tip not found" });
            }

            _context.Tips.Remove(tip);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipExists(int id)
        {
            return _context.Tips.Any(e => e.TipId == id);
        }
    }
}