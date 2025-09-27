namespace SOS_main.Models.DTOs
{
    public class CompleteMaintenanceRequest
    {
        public DateTime? CompletedDate { get; set; }
        public string? CompletionNotes { get; set; }

        // Optional: Update engineer assignments when completing
        public List<EngineerCompletionInfo>? EngineerCompletions { get; set; }
    }
}
