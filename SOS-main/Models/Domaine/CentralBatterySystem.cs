namespace SOS_main.Models.Domaine
{
    public class CentralBatterySystem
    {
        public Guid Id { get; set; }
        public string PanelLocation { get; set; }
        public string PanelModule { get; set; }
        public double ChargingCurrent { get; set; }
        public double DischargingCurrent { get; set; }
        public string LampTest { get; set; }
        public string BatteryTest { get; set; }
        public string EmergencyTest { get; set; }
        public string DisplayManifest { get; set; }
        public string Remarks { get; set; }
        public Guid ModelId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
    }
}
