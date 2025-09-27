using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class ContractEquipment
    {
        public Guid ContractId { get; set; }
        public virtual Contract Contract { get; set; } = null!;
        public Guid EquipmentId { get; set; }
        public virtual Equipment Equipment { get; set; } = null!;
        [MaxLength(50)]
        public string MaintenanceFrequency { get; set; } = "Quarterly"; // Override from EquipmentModel if needed
        public int MaintenanceFrequencyDays { get; set; } = 90; // Override from EquipmentModel if needed
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        // For composite key in EF Core
        public override bool Equals(object? obj)
        {
            if (obj is ContractEquipment other)
                return ContractId == other.ContractId && EquipmentId == other.EquipmentId;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ContractId, EquipmentId);
        }
    }
}
