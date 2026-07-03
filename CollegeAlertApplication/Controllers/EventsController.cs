using CollegeAlertApplication.Data;
using CollegeAlertApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAlertApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/events
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetAll()
        {
            var events = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.CreatedByUser)
                .ToListAsync();
            return Ok(events);
        }

        // GET: api/events/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetById(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.CreatedByUser)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null) return NotFound(new { message = $"Event with id {id} not found" });
            return Ok(ev);
        }

        // POST: api/events
        [HttpPost]
        public async Task<ActionResult<Event>> Create(Event ev)
        {
            ev.CreatedAt = DateTime.Now;
            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = ev.EventId }, ev);
        }

        // PUT: api/events/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Event ev)
        {
            if (id != ev.EventId) return BadRequest(new { message = "EventId in URL does not match body" });

            var existing = await _context.Events.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Event with id {id} not found" });

            existing.Title = ev.Title;
            existing.Description = ev.Description;
            existing.CategoryId = ev.CategoryId;
            existing.Location = ev.Location;
            existing.EventDate = ev.EventDate;
            existing.EventTime = ev.EventTime;
            existing.Organizer = ev.Organizer;
            existing.CreatedBy = ev.CreatedBy;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // DELETE: api/events/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound(new { message = $"Event with id {id} not found" });

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/events/upcoming
        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<Event>>> GetUpcoming()
        {
            var today = DateTime.Today;
            var events = await _context.Events
                .Include(e => e.Category)
                .Where(e => e.EventDate >= today)
                .OrderBy(e => e.EventDate)
                .ToListAsync();
            return Ok(events);
        }
    }
}
