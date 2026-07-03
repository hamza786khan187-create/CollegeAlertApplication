using CollegeAlertApplication.Data;
using CollegeAlertApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAlertApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventRegistrationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventRegistrationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventRegistration>>> GetAll()
        {
            var regs = await _context.EventRegistrations
                .Include(r => r.Event)
                .Include(r => r.User)
                .ToListAsync();
            return Ok(regs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventRegistration>> GetById(int id)
        {
            var reg = await _context.EventRegistrations
                .Include(r => r.Event)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (reg == null) return NotFound(new { message = $"Registration with id {id} not found" });
            return Ok(reg);
        }

        [HttpPost]
        public async Task<ActionResult<EventRegistration>> Create(EventRegistration reg)
        {
            bool alreadyExists = await _context.EventRegistrations
                .AnyAsync(r => r.EventId == reg.EventId && r.UserId == reg.UserId);
            if (alreadyExists)
                return Conflict(new { message = "This user is already registered for this event" });

            reg.RegisteredAt = DateTime.Now;
            _context.EventRegistrations.Add(reg);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = reg.RegistrationId }, reg);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EventRegistration reg)
        {
            if (id != reg.RegistrationId) return BadRequest(new { message = "RegistrationId in URL does not match body" });

            var existing = await _context.EventRegistrations.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Registration with id {id} not found" });

            existing.EventId = reg.EventId;
            existing.UserId = reg.UserId;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg == null) return NotFound(new { message = $"Registration with id {id} not found" });

            _context.EventRegistrations.Remove(reg);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
