using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.DTOs
{
    public class UpdateEngineerAssignmentRequest
    {
        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = "Assigned";

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
