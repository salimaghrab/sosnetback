using System.ComponentModel.DataAnnotations;

namespace SOS_main.Models.DTOs
{
    public class AssignEngineersRequest
    {
        public List<EngineerAssignment> Engineers { get; set; } = new List<EngineerAssignment>();

        [Range(2, 10, ErrorMessage = "Minimum 2 engineers required, maximum 10 allowed")]
        public int MinimumEngineersRequired { get; set; } = 2;
    }
}
