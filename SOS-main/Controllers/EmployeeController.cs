using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using SOS_main.Models.Buisness;
using SOS_main.Models.Domaine;

namespace GestionflottesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly GereEmployee _gereEmployee;

        public EmployeeController(GereEmployee gereEmployee)
        {
            _gereEmployee = gereEmployee;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _gereEmployee.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var emp = await _gereEmployee.GetEmployeeByIdAsync(id);
            if (emp == null) return NotFound(new { message = "Employee not found." });
            return Ok(emp);
        }

        [HttpGet("by-department/{departmentId}")]
        public async Task<IActionResult> GetByDepartment(Guid departmentId)
        {
            var employees = await _gereEmployee.GetEmployeesByDepartmentAsync(departmentId);
            return Ok(employees);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Employee employee)
        {
            try
            {
                employee.Id = Guid.NewGuid();
                await _gereEmployee.AddEmployeeAsync(employee);
                return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
            }
            catch (InvalidOperationException ix)
            {
                return BadRequest(new { message = ix.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error adding employee.", details = ex.Message });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Employee employee)
        {
            try
            {
                employee.Id = id;
                var updated = await _gereEmployee.GetEmployeeByIdAsync(id);
                if (updated == null) return NotFound(new { message = "Employee not found." });

                var result = await _gereEmployee.GetAllEmployeesAsync(); // just to use business layer shape
                // Call business layer update via DAO - business class didn't provide UpdateEmployeeAsync,
                // so we assume you might add it. For now, call the DAO through the business layer by adding a method or call repository directly.
                // We'll attempt to use IEmployeeDAO via GereEmployee if you add UpdateEmployeeAsync; otherwise call DAO directly.

                // For compatibility, assume GereEmployee exposes DeleteEmployeeAsync and AddEmployeeAsync only.
                // Here attempt to call underlying update via business layer would require adding UpdateEmployeeAsync to GereEmployee.
                // If you have UpdateEmployeeAsync in business, replace the line below:
                // var success = await _gereEmployee.UpdateEmployeeAsync(employee);

                // Temporary fallback: return BadRequest instructing to add update method in business layer.
                return BadRequest(new { message = "Update not implemented in business layer. Add UpdateEmployeeAsync to GereEmployee or call DAO directly." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating employee.", details = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _gereEmployee.DeleteEmployeeAsync(id);
                if (!deleted) return NotFound(new { message = "Employee not found or delete failed." });
                return Ok(new { message = "Employee deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting employee.", details = ex.Message });
            }
        }
    }
}
