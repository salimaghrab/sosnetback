using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IEmployeeDAO
    {
        Task<Employee> GetEmployeeByIdAsync(Guid employeeId);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<List<Employee>> GetEmployeesByDepartmentAsync(Guid departmentId);
        Task AddEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(Guid employeeId);
    }
}
