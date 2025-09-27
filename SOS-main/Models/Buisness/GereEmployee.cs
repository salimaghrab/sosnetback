using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Models.Buisness
{
    public class GereEmployee
    {
        private readonly IEmployeeDAO _employeeDAO;
        private readonly IDepartmentDAO _departmentDAO;

        public GereEmployee(IEmployeeDAO employeeDAO, IDepartmentDAO departmentDAO)
        {
            _employeeDAO = employeeDAO;
            _departmentDAO = departmentDAO;
        }

        public Task<Employee> GetEmployeeByIdAsync(Guid employeeId)
        {
            return _employeeDAO.GetEmployeeByIdAsync(employeeId);
        }

        public Task<List<Employee>> GetAllEmployeesAsync()
        {
            return _employeeDAO.GetAllEmployeesAsync();
        }

        public Task<List<Employee>> GetEmployeesByDepartmentAsync(Guid departmentId)
        {
            return _employeeDAO.GetEmployeesByDepartmentAsync(departmentId);
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            // Validate department exists
            var departmentExists = await _departmentDAO.DepartmentExistsAsync(employee.DepartmentId);
            if (!departmentExists)
            {
                throw new InvalidOperationException("Department does not exist");
            }

            employee.Id = Guid.NewGuid();
            await _employeeDAO.AddEmployeeAsync(employee);
        }

        public Task<bool> DeleteEmployeeAsync(Guid employeeId)
        {
            return _employeeDAO.DeleteEmployeeAsync(employeeId);
        }

    }
}
