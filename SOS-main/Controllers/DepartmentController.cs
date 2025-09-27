using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using SOS_main.Models.Buisness;
using SOS_main.Models.Domaine;

namespace GestionflottesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly GereDepartment _gereDepartment;

        public DepartmentController(GereDepartment gereDepartment)
        {
            _gereDepartment = gereDepartment;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _gereDepartment.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dept = await _gereDepartment.GetDepartmentByIdAsync(id);
            if (dept == null) return NotFound(new { message = "Department not found." });
            return Ok(dept);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Department department)
        {
            try
            {
                department.Id = Guid.NewGuid();
                await _gereDepartment.AddDepartmentAsync(department);
                return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating department.", details = ex.Message });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Department department)
        {
            try
            {
                department.Id = id;
                var updated = await _gereDepartment.UpdateDepartmentAsync(department);
                if (!updated) return NotFound(new { message = "Department not found or update failed." });
                return Ok(new { message = "Department updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating department.", details = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _gereDepartment.DeleteDepartmentAsync(id);
                if (!deleted) return NotFound(new { message = "Department not found or delete failed." });
                return Ok(new { message = "Department deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting department.", details = ex.Message });
            }
        }
    }
}
