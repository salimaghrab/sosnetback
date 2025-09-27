namespace SOS_main.Models.DTOs
{
    public class EngineerCompletionInfo
    {
        public Guid EngineerId { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
    }
}
