namespace SOS_main.Models.Domaine
{
    public class Cylinder
    {
        public Guid Id { get; set; }
        public string CylinderModel { get; set; }
        public string ChemType { get; set; }
        public string PressureStatus { get; set; }
        public double GrossWeight { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string PressureUnit { get; set; }
        public Guid ModelId { get; set; }
        public Guid DryChemicalSystemId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public DryChemicalSystem DryChemicalSystem { get; set; }
    }
}
