using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace SOS_main.Models.Domaine
{

    public class Contract
    {
        public Guid Id { get; set; }
        [MaxLength(100)]
        public string? ContractNumber { get; set; }
        public Guid SiteId { get; set; }
        public virtual Site? Site { get; set; } = null!;
        public Guid? ResponsibleEngineerId { get; set; }
        public virtual Engineer? ResponsibleEngineer { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationYears { get; set; }
        [MaxLength(50)]
        public string Status { get; set; } = "Active";
        public decimal? ContractValue { get; set; }
        [MaxLength(10)]
        public string Currency { get; set; } = "QAR";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
        public virtual ICollection<ContractEquipment> ContractEquipments { get; set; } = new List<ContractEquipment>();

        // Computed properties
        public bool IsExpired => EndDate < DateTime.UtcNow;
        public bool IsNearingExpiry => EndDate <= DateTime.UtcNow.AddDays(30);
        public int DaysRemaining => (EndDate - DateTime.UtcNow).Days;
    }
}