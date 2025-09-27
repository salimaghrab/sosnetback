namespace SOS_main.Models.Domaine
{
    public class Employee
    {
       public  Guid Id { get; set; }

        // Foreign key to Department
        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string Name { get; set; }
        public string Nationality  { get; set; }

    }
}
