using CollegeAlertApplication.Data;
using CollegeAlertApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAlertApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NotificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notification>>> GetAll()
        {
            var items = await _context.Notifications
                .Include(n => n.Event)
                .Include(n => n.User)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> GetById(int id)
        {
            var item = await _context.Notifications
                .Include(n => n.Event)
                .Include(n => n.User)
                .FirstOrDefaultAsync(n => n.NotificationId == id);

            if (item == null) return NotFound(new { message = $"Notification with id {id} not found" });
            return Ok(item);
        }

        // GET: api/notifications/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetByUser(int userId)
        {
            var items = await _context.Notifications
                .Include(n => n.Event)
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<Notification>> Create(Notification notification)
        {
            notification.SentAt = DateTime.Now;
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = notification.NotificationId }, notification);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Notification notification)
        {
            if (id != notification.NotificationId) return BadRequest(new { message = "NotificationId in URL does not match body" });

            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Notification with id {id} not found" });

            existing.EventId = notification.EventId;
            existing.UserId = notification.UserId;
            existing.Message = notification.Message;
            existing.IsRead = notification.IsRead;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // PUT: api/notifications/5/mark-read
        [HttpPut("{id}/mark-read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Notification with id {id} not found" });

            existing.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Notifications.FindAsync(id);
            if (item == null) return NotFound(new { message = $"Notification with id {id} not found" });

            _context.Notifications.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
