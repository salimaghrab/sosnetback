using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IDepartmentDAO
    {
        Task<Department> GetDepartmentByIdAsync(Guid departmentId);
        Task<List<Department>> GetAllDepartmentsAsync();
        Task AddDepartmentAsync(Department department);
        Task<bool> UpdateDepartmentAsync(Department department);
        Task<bool> DeleteDepartmentAsync(Guid departmentId);
        Task<bool> DepartmentExistsAsync(Guid departmentId);
    }
}
