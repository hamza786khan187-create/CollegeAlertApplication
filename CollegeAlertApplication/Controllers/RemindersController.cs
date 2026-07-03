using CollegeAlertApplication.Data;
using CollegeAlertApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAlertApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RemindersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RemindersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reminder>>> GetAll()
        {
            var items = await _context.Reminders
                .Include(r => r.Event)
                .Include(r => r.User)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reminder>> GetById(int id)
        {
            var item = await _context.Reminders
                .Include(r => r.Event)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReminderId == id);

            if (item == null) return NotFound(new { message = $"Reminder with id {id} not found" });
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Reminder>> Create(Reminder reminder)
        {
            _context.Reminders.Add(reminder);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = reminder.ReminderId }, reminder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Reminder reminder)
        {
            if (id != reminder.ReminderId) return BadRequest(new { message = "ReminderId in URL does not match body" });

            var existing = await _context.Reminders.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Reminder with id {id} not found" });

            existing.EventId = reminder.EventId;
            existing.UserId = reminder.UserId;
            existing.RemindBeforeMinutes = reminder.RemindBeforeMinutes;
            existing.IsActive = reminder.IsActive;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Reminders.FindAsync(id);
            if (item == null) return NotFound(new { message = $"Reminder with id {id} not found" });

            _context.Reminders.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
