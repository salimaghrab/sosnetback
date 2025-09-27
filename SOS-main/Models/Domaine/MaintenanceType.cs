using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class MaintenanceType
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Code { get; set; } = string.Empty;

        public int IntervalDays { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
    }
}
