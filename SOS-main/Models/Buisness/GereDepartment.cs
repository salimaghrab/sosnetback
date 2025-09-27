using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Models.Buisness
{
    public class GereDepartment
    {
        private readonly IDepartmentDAO _departmentDAO;

        public GereDepartment(IDepartmentDAO departmentDAO)
        {
            _departmentDAO = departmentDAO;
        }

        public Task<Department> GetDepartmentByIdAsync(Guid departmentId)
        {
            return _departmentDAO.GetDepartmentByIdAsync(departmentId);
        }

        public Task<List<Department>> GetAllDepartmentsAsync()
        {
            return _departmentDAO.GetAllDepartmentsAsync();
        }

        public async Task AddDepartmentAsync(Department department)
        {
            department.Id = Guid.NewGuid();
            await _departmentDAO.AddDepartmentAsync(department);
        }

        public async Task<bool> UpdateDepartmentAsync(Department department)
        {
            var exists = await _departmentDAO.DepartmentExistsAsync(department.Id);
            if (!exists)
            {
                return false;
            }

            return await _departmentDAO.UpdateDepartmentAsync(department);
        }

        public Task<bool> DeleteDepartmentAsync(Guid departmentId)
        {
            return _departmentDAO.DeleteDepartmentAsync(departmentId);
        }
    }
}
