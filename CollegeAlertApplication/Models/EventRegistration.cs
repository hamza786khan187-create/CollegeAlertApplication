using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAlertApplication.Models
{
    [Table("EventRegistrations")]
    public class EventRegistration
    {
        [Key]
        public int RegistrationId { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public Event? Event { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
