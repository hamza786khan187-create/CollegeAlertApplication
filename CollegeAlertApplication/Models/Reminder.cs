using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAlertApplication.Models
{
    [Table("Reminders")]
    public class Reminder
    {
        [Key]
        public int ReminderId { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public Event? Event { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public int RemindBeforeMinutes { get; set; } = 60;

        public bool IsActive { get; set; } = true;
    }
}
