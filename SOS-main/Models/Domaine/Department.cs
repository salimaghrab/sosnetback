namespace SOS_main.Models.Domaine
{
    public class Department
    {
        public Guid Id { get; set; }
        public string TypeDepartment { get; set; }

        // Navigation property for employees in this department
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    }
}
