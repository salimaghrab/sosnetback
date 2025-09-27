using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceTypesController : ControllerBase
    {
        private readonly IMaintenanceTypeDAO _maintenanceTypeDAO;

        public MaintenanceTypesController(IMaintenanceTypeDAO maintenanceTypeDAO)
        {
            _maintenanceTypeDAO = maintenanceTypeDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<MaintenanceType>>> GetAllMaintenanceTypes()
        {
            try
            {
                var maintenanceTypes = await _maintenanceTypeDAO.GetAllMaintenanceTypesAsync();
                return Ok(maintenanceTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceType>> GetMaintenanceTypeById(Guid id)
        {
            try
            {
                var maintenanceType = await _maintenanceTypeDAO.GetMaintenanceTypeByIdAsync(id);
                if (maintenanceType == null)
                {
                    return NotFound($"MaintenanceType with ID {id} not found");
                }
                return Ok(maintenanceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<MaintenanceType>> AddMaintenanceType([FromBody] MaintenanceType maintenanceType)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addedMaintenanceType = await _maintenanceTypeDAO.AddMaintenanceTypeAsync(maintenanceType);
                return CreatedAtAction(nameof(GetMaintenanceTypeById), new { id = addedMaintenanceType.Id }, addedMaintenanceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
