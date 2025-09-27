using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class Engineer
    {
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [MaxLength(255)]
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(50)]
        public string? Phone { get; set; }
        public bool IsActive { get; set; } = true;

        // Engineer skills/specializations
        [MaxLength(200)]
        public string? Specializations { get; set; }

        // Availability status
        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Contract> ResponsibleContracts { get; set; } = new List<Contract>();
        public virtual ICollection<Maintenance> AssignedMaintenances { get; set; } = new List<Maintenance>();
        public virtual ICollection<MaintenanceEngineer> MaintenanceEngineers { get; set; } = new List<MaintenanceEngineer>();

        // Computed properties
        public int ActiveMaintenancesCount => MaintenanceEngineers.Count(me => me.IsActive &&
            (me.Maintenance.Status == "Scheduled" || me.Maintenance.Status == "InProgress"));
    }
}
