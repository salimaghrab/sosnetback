namespace SOS_main.Models.Domaine
{
    public class DryChemicalSystem
    {
        public Guid Id { get; set; }
        public string Location { get; set; }
        public int NoOfActuators { get; set; }
        public int NoOfSprinkler { get; set; }
        public int NoOfManualPullStation { get; set; }
        public int NoOfLowPressureSwitch { get; set; }
        public int NoOfSounders { get; set; }
        public int NoOfSolenoids { get; set; }
        public int NoOfCylinders { get; set; }
        public Guid ModelId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public ICollection<Cylinder> Cylinders { get; set; } = new List<Cylinder>();
    }
}
