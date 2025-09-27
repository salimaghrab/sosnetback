using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using SOS_main.Models.DTOs;
using System.ComponentModel.DataAnnotations;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenancesController : ControllerBase
    {
        private readonly IMaintenanceDAO _maintenanceDAO;
        private readonly IContractDAO _contractDAO;
        private readonly IEquipmentDAO _equipmentDAO;

        public MaintenancesController(
            IMaintenanceDAO maintenanceDAO,
            IContractDAO contractDAO,
            IEquipmentDAO equipmentDAO)
        {
            _maintenanceDAO = maintenanceDAO;
            _contractDAO = contractDAO;
            _equipmentDAO = equipmentDAO;
        }

        // Existing endpoints remain the same
        [HttpGet]
        public async Task<ActionResult<List<Maintenance>>> GetAllMaintenances()
        {
            try
            {
                var maintenances = await _maintenanceDAO.GetAllMaintenancesAsync();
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
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }
                return Ok(maintenance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // NEW: Engineer assignment endpoints
        [HttpPost("{id}/assign-engineers")]
        public async Task<ActionResult> AssignEngineersToMaintenance(Guid id, [FromBody] AssignEngineersRequest request)
        {
            try
            {
                // Validate request
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (request.Engineers.Count < 2)
                {
                    return BadRequest("Minimum 2 engineers must be assigned to maintenance");
                }

                // Check if maintenance exists
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }

                // Check if maintenance can still be assigned engineers
                if (maintenance.Status == "Completed" || maintenance.Status == "Cancelled")
                {
                    return BadRequest($"Cannot assign engineers to {maintenance.Status.ToLower()} maintenance");
                }

                // Validate engineer IDs exist and are active
                var engineerIds = request.Engineers.Select(e => e.EngineerId).Distinct().ToList();
                if (engineerIds.Count != request.Engineers.Count)
                {
                    return BadRequest("Duplicate engineer assignments are not allowed");
                }

                // Assign engineers
                var success = await _maintenanceDAO.AssignEngineersToMaintenanceAsync(id, request.Engineers);
                if (success)
                {
                    // Update minimum engineers required if specified
                    if (request.MinimumEngineersRequired != maintenance.MinimumEngineersRequired)
                    {
                        maintenance.MinimumEngineersRequired = request.MinimumEngineersRequired;
                        await _maintenanceDAO.UpdateMaintenanceAsync(maintenance);
                    }

                    return Ok(new
                    {
                        message = $"Successfully assigned {request.Engineers.Count} engineers to maintenance",
                        maintenanceId = id,
                        assignedEngineers = request.Engineers.Count,
                        minimumRequired = request.MinimumEngineersRequired
                    });
                }

                return BadRequest("Failed to assign engineers to maintenance");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}/engineers/{engineerId}")]
        public async Task<ActionResult> RemoveEngineerFromMaintenance(Guid id, Guid engineerId)
        {
            try
            {
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }

                if (maintenance.Status == "Completed" || maintenance.Status == "Cancelled")
                {
                    return BadRequest($"Cannot modify engineer assignments for {maintenance.Status.ToLower()} maintenance");
                }

                var success = await _maintenanceDAO.RemoveEngineerFromMaintenanceAsync(id, engineerId);
                if (success)
                {
                    return Ok(new { message = "Engineer removed from maintenance successfully" });
                }

                return BadRequest("Failed to remove engineer from maintenance or engineer not assigned");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}/engineers")]
        public async Task<ActionResult<List<Engineer>>> GetAssignedEngineers(Guid id)
        {
            try
            {
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }

                var engineers = await _maintenanceDAO.GetAssignedEngineersAsync(id);
                return Ok(engineers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("available-engineers")]
        public async Task<ActionResult<List<Engineer>>> GetAvailableEngineers([FromQuery] DateTime maintenanceDate)
        {
            try
            {
                var engineers = await _maintenanceDAO.GetAvailableEngineersAsync(maintenanceDate);
                return Ok(engineers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}/validate-engineers")]
        public async Task<ActionResult<MaintenanceValidationResult>> ValidateMaintenanceEngineers(Guid id)
        {
            try
            {
                var result = await _maintenanceDAO.ValidateMaintenanceEngineersAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("needing-engineers")]
        public async Task<ActionResult<List<Maintenance>>> GetMaintenancesNeedingEngineers()
        {
            try
            {
                var maintenances = await _maintenanceDAO.GetMaintenancesNeedingEngineersAsync();
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}/engineers/{engineerId}")]
        public async Task<ActionResult> UpdateEngineerAssignment(Guid id, Guid engineerId, [FromBody] UpdateEngineerAssignmentRequest request)
        {
            try
            {
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }

                var success = await _maintenanceDAO.UpdateEngineerAssignmentAsync(id, engineerId, request.Role, request.Notes);
                if (success)
                {
                    return Ok(new { message = "Engineer assignment updated successfully" });
                }

                return BadRequest("Failed to update engineer assignment or engineer not assigned to this maintenance");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("engineer-workload")]
        public async Task<ActionResult<Dictionary<Guid, int>>> GetEngineerWorkload(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (endDate <= startDate)
                {
                    return BadRequest("End date must be after start date");
                }

                var workload = await _maintenanceDAO.GetEngineerWorkloadAsync(startDate, endDate);
                return Ok(workload);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Enhanced complete maintenance endpoint
        [HttpPost("{id}/complete")]
        public async Task<ActionResult> CompleteMaintenance(Guid id, [FromBody] CompleteMaintenanceRequest request)
        {
            try
            {
                var maintenance = await _maintenanceDAO.GetMaintenanceByIdAsync(id);
                if (maintenance == null)
                {
                    return NotFound($"Maintenance with ID {id} not found");
                }

                if (maintenance.Status == "Completed")
                {
                    return BadRequest("Maintenance is already completed");
                }

                // Validate that minimum engineers are assigned
                var validation = await _maintenanceDAO.ValidateMaintenanceEngineersAsync(id);
                if (!validation.IsValid)
                {
                    return BadRequest($"Cannot complete maintenance: {string.Join(", ", validation.ValidationErrors)}");
                }

                // Update maintenance
                maintenance.Status = "Completed";
                maintenance.CompletedDate = request.CompletedDate ?? DateTime.UtcNow;
                maintenance.CompletionNotes = request.CompletionNotes;
                maintenance.UpdatedAt = DateTime.UtcNow;

                await _maintenanceDAO.UpdateMaintenanceAsync(maintenance);

                // Update equipment last maintenance date
                var equipment = await _equipmentDAO.GetEquipmentByIdAsync(maintenance.EquipmentId);
                if (equipment != null)
                {
                    equipment.LastMaintenanceDate = maintenance.CompletedDate.Value;
                    equipment.UpdatedAt = DateTime.UtcNow;
                    await _equipmentDAO.UpdateEquipmentAsync(equipment);
                }

                return Ok(new
                {
                    message = "Maintenance completed successfully",
                    maintenance,
                    assignedEngineers = validation.AssignedEngineers
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("dashboard-stats")]
        public async Task<ActionResult> GetMaintenanceDashboardStats()
        {
            try
            {
                var allMaintenances = await _maintenanceDAO.GetAllMaintenancesAsync();
                var maintenancesNeedingEngineers = await _maintenanceDAO.GetMaintenancesNeedingEngineersAsync();
                var today = DateTime.UtcNow.Date;

                var stats = new
                {
                    TotalMaintenances = allMaintenances.Count,
                    ScheduledCount = allMaintenances.Count(m => m.Status == "Scheduled"),
                    CompletedCount = allMaintenances.Count(m => m.Status == "Completed"),
                    OverdueCount = allMaintenances.Count(m => m.IsOverdue),
                    NeedingEngineersCount = maintenancesNeedingEngineers.Count,
                    CompletionRate = allMaintenances.Any()
                        ? (decimal)allMaintenances.Count(m => m.Status == "Completed") / allMaintenances.Count * 100
                        : 0,
                    EngineerAssignmentRate = allMaintenances.Where(m => m.Status != "Completed").Any()
                        ? (decimal)(allMaintenances.Count(m => m.Status != "Completed") - maintenancesNeedingEngineers.Count) /
                          allMaintenances.Count(m => m.Status != "Completed") * 100
                        : 100
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Keep existing endpoints...
        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult<List<Maintenance>>> GetMaintenancesByContract(Guid contractId)
        {
            try
            {
                var maintenances = await _maintenanceDAO.GetMaintenancesByContractAsync(contractId);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("equipment/{equipmentId}")]
        public async Task<ActionResult<List<Maintenance>>> GetMaintenancesByEquipment(Guid equipmentId)
        {
            try
            {
                var maintenances = await _maintenanceDAO.GetMaintenancesByEquipmentAsync(equipmentId);
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("scheduled")]
        public async Task<ActionResult<List<Maintenance>>> GetScheduledMaintenances()
        {
            try
            {
                var maintenances = await _maintenanceDAO.GetScheduledMaintenancesAsync();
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
                var maintenances = await _maintenanceDAO.GetOverdueMaintenancesAsync();
                return Ok(maintenances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("generate-for-contract/{contractId}")]
        public async Task<ActionResult> GenerateMaintenanceForContract(Guid contractId)
        {
            try
            {
                var exists = await _contractDAO.ContractExistsAsync(contractId);
                if (!exists)
                {
                    return NotFound($"Contract with ID {contractId} not found");
                }

                var generated = await _maintenanceDAO.GenerateAndSaveMaintenanceScheduleAsync(contractId);
                if (generated)
                {
                    return Ok(new { message = "Maintenance schedule generated successfully for contract" });
                }

                return BadRequest("Failed to generate maintenance schedule. Check if contract has equipment assigned.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("regenerate-for-contract/{contractId}")]
        public async Task<ActionResult> RegenerateMaintenanceForContract(Guid contractId)
        {
            try
            {
                var exists = await _contractDAO.ContractExistsAsync(contractId);
                if (!exists)
                {
                    return NotFound($"Contract with ID {contractId} not found");
                }

                var regenerated = await _maintenanceDAO.RegenerateMaintenanceScheduleAsync(contractId);
                if (regenerated)
                {
                    return Ok(new { message = "Maintenance schedule regenerated successfully for contract" });
                }

                return BadRequest("Failed to regenerate maintenance schedule");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}