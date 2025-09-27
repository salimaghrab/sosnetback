
using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class MaintenanceEngineer
    {
        public Guid Id { get; set; }
        public Guid MaintenanceId { get; set; }
        public virtual Maintenance Maintenance { get; set; } = null!;
        public Guid EngineerId { get; set; }
        public virtual Engineer Engineer { get; set; } = null!;

        [MaxLength(50)]
        public string Role { get; set; } = "Assigned"; // "Primary", "Secondary", "Supervisor", "Assigned"

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
