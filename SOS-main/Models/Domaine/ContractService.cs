namespace SOS_main.Models.Domaine
{
    public class ContractService
    {
        public Guid Id { get; set; }

        public Guid ContractId { get; set; }
        public virtual Contract Contract { get; set; } = null!;

        public Guid ServiceTypeId { get; set; }
        public virtual ServiceType ServiceType { get; set; } = null!;

        public int Quantity { get; set; } = 1;
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

}
