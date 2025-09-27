using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceDAO _maintenanceService;

        public MaintenanceController(IMaintenanceDAO maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Maintenance>>> GetAllMaintenances()
        {
            try
            {
                var maintenances = await _maintenanceService.GetAllMaintenancesAsync();
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Maintenance>> GetMaintenanceById(Guid id)
        {
            try
            {
                var maintenance = await _maintenanceService.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                    return NotFound($"Maintenance with ID {id} not found");
                return Ok(maintenance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        public async Task<ActionResult> CreateMaintenance([FromBody] Maintenance maintenance)
        {
            try
            {
                if (maintenance == null)
                    return BadRequest("Maintenance data is required");

                maintenance.Id = Guid.NewGuid();
                await _maintenanceService.AddMaintenanceAsync(maintenance);
                return CreatedAtAction(nameof(GetMaintenanceById), new { id = maintenance.Id }, maintenance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


/*

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateMaintenance(Guid id, [FromBody] Maintenance maintenance)
        {
            try
            {
                if (maintenance == null || maintenance.Id != id)
                    return BadRequest("Invalid maintenance data");

                var exists = await _maintenanceService.MaintenanceExistsAsync(id);
                if (!exists)
                    return NotFound($"Maintenance with ID {id} not found");

                var updated = await _maintenanceService.UpdateMaintenanceAsync(maintenance);
                if (!updated)
                    return StatusCode(500, "Failed to update maintenance");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMaintenance(Guid id)
        {
            try
            {
                var exists = await _maintenanceService.MaintenanceExistsAsync(id);
                if (!exists)
                    return NotFound($"Maintenance with ID {id} not found");

                var deleted = await _maintenanceService.DeleteMaintenanceAsync(id);
                if (!deleted)
                    return StatusCode(500, "Failed to delete maintenance");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult<List<Maintenance>>> GetMaintenancesByContract(Guid contractId)
        {
            try
            {
                var maintenances = await _maintenanceService.FindByContractIdAsync(contractId);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("engineer/{engineer}")]
        public async Task<ActionResult<List<Maintenance>>> GetMaintenancesByEngineer(string engineer)
        {
            try
            {
                var maintenances = await _maintenanceService.FindByEngineerAsync(engineer);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<List<Maintenance>>> GetOverdueMaintenances()
        {
            try
            {
                var maintenances = await _maintenanceService.FindOverdueMaintenancesAsync();
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("upcoming/{daysAhead}")]
        public async Task<ActionResult<List<Maintenance>>> GetUpcomingMaintenances(int daysAhead)
        {
            try
            {
                var maintenances = await _maintenanceService.FindUpcomingMaintenancesAsync(daysAhead);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        
        [HttpGet("search/status/{status}")]
        public async Task<ActionResult<List<Maintenance>>> FindByStatus(string status)
        {
            try
            {
                var maintenances = await _maintenanceService.FindByStatusAsync(status);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       /* [HttpPatch("{id}/complete")]
        public async Task<ActionResult> CompleteMaintenance(Guid id, [FromBody] string remarks = null)
        {
            try
            {
                var exists = await _maintenanceService.MaintenanceExistsAsync(id);
                if (!exists)
                    return NotFound($"Maintenance with ID {id} not found");

                var completed = await _maintenanceService.CompleteMaintenanceAsync(id, remarks);
                if (!completed)
                    return StatusCode(500, "Failed to complete maintenance");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }*/

        // Bulk import endpoint for your maintenance schedule data
        [HttpPost("bulk-import")]
        public async Task<ActionResult> BulkImportMaintenances([FromBody] List<Maintenance> maintenances)
        {
            try
            {
                if (maintenances == null || !maintenances.Any())
                    return BadRequest("Maintenances data is required");

                foreach (var maintenance in maintenances)
                {
                    maintenance.Id = Guid.NewGuid();
                    await _maintenanceService.AddMaintenanceAsync(maintenance);
                }

                return Ok($"Successfully imported {maintenances.Count} maintenance records");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
