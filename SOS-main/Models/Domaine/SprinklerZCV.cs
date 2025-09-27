namespace SOS_main.Models.Domaine
{
    public class SprinklerZCV
    {
        public Guid Id { get; set; }
        public string ZcvLocation { get; set; }
        public string ZcvSize { get; set; }
        public double PressureReading { get; set; }
        public bool AlarmValveSupervisor { get; set; }
        public bool WaterSwitchTested { get; set; }
        public string Remarks { get; set; }
        public Guid ModelId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
    }
}
