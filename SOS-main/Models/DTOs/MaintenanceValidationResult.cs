namespace SOS_main.Models.DTOs
{
    public class MaintenanceValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> ValidationErrors { get; set; } = new List<string>();
        public int RequiredEngineers { get; set; }
        public int AssignedEngineers { get; set; }
        public List<string> MissingEngineers { get; set; } = new List<string>();
    }
}
