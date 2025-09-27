using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class Equipment
    {
        public Guid Id { get; set; }
        public Guid EquipmentModelId { get; set; }
        public virtual EquipmentModel? EquipmentModel { get; set; } = null!;
        [MaxLength(100)]
        public string SerialNumber { get; set; } = string.Empty;
        [MaxLength(255)]
        public string Location { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        [MaxLength(50)]
        public string Status { get; set; } = "Active";
        public bool BackupAvailable { get; set; }
        public bool EmergencyStickerUpdated { get; set; }
        public bool HasZoneChart { get; set; }
        public bool HasOMManual { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ContractEquipment> ContractEquipments { get; set; } = new List<ContractEquipment>();
        public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
    }
}
