namespace SOS_main.Models.IDAO
{
    public class CreateContractDTO
    {
        public string? ContractNumber { get; set; }
        public Guid SiteId { get; set; }
        public Guid? ResponsibleEngineerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationYears { get; set; }
        public string Status { get; set; } = "Active";
        public decimal? ContractValue { get; set; }
        public string Currency { get; set; } = "QAR";

        // List of equipment IDs to include in this contract
        public List<Guid> EquipmentIds { get; set; } = new List<Guid>();
    }
}
