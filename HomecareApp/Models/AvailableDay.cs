using System.ComponentModel.DataAnnotations;

namespace HomecareApp.Models
{
    public class AvailableDay
    {
        public int AvailableDayId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public string HealthcareWorker { get; set; } = string.Empty;
        
        public string? Notes { get; set; }
        
        // Navigation property
        public virtual List<Appointment>? Appointments { get; set; }
    }
}