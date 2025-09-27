using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.Domaine
{
    public class ServiceType
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ContractService> ContractServices { get; set; } = new List<ContractService>();
    }
}
