using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.DTOs
{
    public class EngineerAssignment
    {
        [Required]
        public Guid EngineerId { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } = "Assigned"; // "Primary", "Secondary", "Supervisor", "Assigned"

        [MaxLength(500)]
        public string? Notes { get; set; }
    }

}
