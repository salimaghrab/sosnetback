using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class Maintenance
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public virtual Contract Contract { get; set; } = null!;
        public Guid EquipmentId { get; set; }
        public virtual Equipment Equipment { get; set; } = null!;
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // Keep for backward compatibility - primary engineer
        public Guid? AssignedEngineerId { get; set; }
        public virtual Engineer? AssignedEngineer { get; set; }

        // New: Multiple engineers assignment
        public virtual ICollection<MaintenanceEngineer> MaintenanceEngineers { get; set; } = new List<MaintenanceEngineer>();

        [MaxLength(50)]
        public string Status { get; set; } = "Scheduled"; // "Scheduled", "InProgress", "Completed", "Cancelled", "Overdue"
        [MaxLength(50)]
        public string MaintenanceType { get; set; } = "Preventive"; // "Preventive", "Corrective", "Emergency"
        [MaxLength(100)]
        public string? Period { get; set; } // "Q1 2024", "January 2024", etc.
        public string? Remarks { get; set; }
        public string? CompletionNotes { get; set; }

        // Minimum engineers required (default 2)
        public int MinimumEngineersRequired { get; set; } = 2;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties
        public bool IsOverdue => !CompletedDate.HasValue && ScheduledDate < DateTime.UtcNow;
        public int DaysOverdue => IsOverdue ? (DateTime.UtcNow - ScheduledDate).Days : 0;

        // New computed properties for engineer validation
        public bool HasMinimumEngineers => MaintenanceEngineers.Count(me => me.IsActive) >= MinimumEngineersRequired;
        public int AssignedEngineersCount => MaintenanceEngineers.Count(me => me.IsActive);
        public List<Engineer> AssignedEngineers => MaintenanceEngineers.Where(me => me.IsActive).Select(me => me.Engineer).ToList();
    }
}
