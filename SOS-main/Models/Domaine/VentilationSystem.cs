namespace SOS_main.Models.Domaine
{
    public class VentilationSystem
    {
        public Guid Id { get; set; }
        public string SystemType { get; set; }
        public string Location { get; set; }
        public Guid ModelId { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public ICollection<FanControlPanel> FanControlPanels { get; set; } = new List<FanControlPanel>();
        public ICollection<Fan> Fans { get; set; } = new List<Fan>();
    }
}
