namespace SOS_main.Models.Domaine
{
    public class Fan
    {
        public Guid Id { get; set; }
        public int FanNumber { get; set; }
        public string SerialNo { get; set; }
        public int Rpm { get; set; }
        public double ControlVoltage { get; set; }
        public double MotorAmperage { get; set; }
        public string Remarks { get; set; }
        public Guid ModelId { get; set; }
        public Guid VentilationSystemId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public VentilationSystem VentilationSystem { get; set; }
    }
}
