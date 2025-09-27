    using System.ComponentModel.DataAnnotations;

    namespace SOS_main.Models.Domaine
    {
        public class EquipmentModel
        {
            public Guid Id { get; set; }
            public Guid BrandId { get; set; }
            public virtual Brand? Brand { get; set; } = null!;
            [MaxLength(255)]
            public string? ModelName { get; set; }
            [MaxLength(50)]
            public string? SystemType { get; set; } // Addressable, Conventional, Wireless
            [MaxLength(100)]
            public string? Category { get; set; } // FACP, Detector, Notification, Suppression
            [MaxLength(100)]
            public string? SubCategory { get; set; } // Smoke Detector, Heat Detector, etc.
            public string? Description { get; set; }
            public string? Specifications { get; set; }
            public string? MaintenanceRequirements { get; set; }
            public int RecommendedMaintenanceInterval { get; set; } = 90; // Days
            [MaxLength(50)]
            public string MaintenanceFrequency { get; set; } = "Quarterly"; // Monthly, Quarterly, SemiAnnual, Annual
            public int MaintenanceFrequencyDays { get; set; } = 90; // 30=Monthly, 90=Quarterly, 180=SemiAnnual, 365=Annual
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

            // Navigation properties
            public virtual ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
        }
    }
