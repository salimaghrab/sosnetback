namespace SOS_main.Models.Domaine
{
    public class FireAlarmSystem
    {
        public Guid Id { get; set; }
        public string SerialNumber { get; set; }
        public string Location { get; set; }
        public double DecibelReading { get; set; }
        public string Remarks { get; set; }
        public Guid ModelId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
    }
}
