using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentDAO _equipmentService;

        public EquipmentController(IEquipmentDAO equipmentService)
        {
            _equipmentService = equipmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Equipment>>> GetAllEquipments()
        {
            try
            {
                var equipments = await _equipmentService.GetAllEquipmentsAsync();
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Equipment>> GetEquipmentById(Guid id)
        {
            try
            {
                var equipment = await _equipmentService.GetEquipmentByIdAsync(id);
                if (equipment == null)
                    return NotFound($"Equipment with ID {id} not found");
                return Ok(equipment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get equipment by site for contract creation workflow
        /// </summary>
        [HttpGet("site/{siteId}")]
        public async Task<ActionResult<List<Equipment>>> GetEquipmentsBySite(Guid siteId)
        {
            try
            {
                var equipments = await _equipmentService.FindBySiteIdAsync(siteId);
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get equipment selection data for contract creation with maintenance frequencies
        /// </summary>
        [HttpGet("site/{siteId}/for-contract")]
        public async Task<ActionResult<List<EquipmentForContractDto>>> GetEquipmentForContract(Guid siteId)
        {
            try
            {
                var equipments = await _equipmentService.FindBySiteIdAsync(siteId);

                var equipmentForContract = equipments.Select(e => new EquipmentForContractDto
                {
                    EquipmentId = e.Id,
                    SerialNumber = e.SerialNumber ?? "N/A",
                    Location = e.Location ?? "N/A",
                    ModelName = e.EquipmentModel?.ModelName ?? "Unknown",
                    Category = e.EquipmentModel?.Category ?? "Unknown",
                    SystemType = e.EquipmentModel?.SystemType ?? "Unknown",
                    Status = e.Status ?? "Active",
                    InstallationDate = e.InstallationDate,
                    DefaultMaintenanceFrequency = e.EquipmentModel?.MaintenanceFrequency ?? "Quarterly",
                    DefaultMaintenanceFrequencyDays = e.EquipmentModel?.MaintenanceFrequencyDays ?? 90,
                    BrandName = e.EquipmentModel?.Brand?.Name ?? "Unknown"
                }).ToList();

                return Ok(equipmentForContract);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateEquipment([FromBody] Equipment equipment)
        {
            try
            {
                if (equipment == null)
                    return BadRequest("Equipment data is required");

                equipment.Id = Guid.NewGuid();
                equipment.CreatedAt = DateTime.UtcNow;
                equipment.UpdatedAt = DateTime.UtcNow;

                await _equipmentService.AddEquipmentAsync(equipment);
                return CreatedAtAction(nameof(GetEquipmentById), new { id = equipment.Id }, equipment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEquipment(Guid id, [FromBody] Equipment equipment)
        {
            try
            {
                if (equipment == null || equipment.Id != id)
                    return BadRequest("Invalid equipment data");

                var exists = await _equipmentService.EquipmentExistsAsync(id);
                if (!exists)
                    return NotFound($"Equipment with ID {id} not found");

                equipment.UpdatedAt = DateTime.UtcNow;
                var updated = await _equipmentService.UpdateEquipmentAsync(equipment);
                if (!updated)
                    return StatusCode(500, "Failed to update equipment");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEquipment(Guid id)
        {
            try
            {
                var exists = await _equipmentService.EquipmentExistsAsync(id);
                if (!exists)
                    return NotFound($"Equipment with ID {id} not found");

                var deleted = await _equipmentService.DeleteEquipmentAsync(id);
                if (!deleted)
                    return StatusCode(500, "Failed to delete equipment");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("model/{equipmentModelId}")]
        public async Task<ActionResult<List<Equipment>>> GetEquipmentsByModel(Guid equipmentModelId)
        {
            try
            {
                var equipments = await _equipmentService.FindByEquipmentModelIdAsync(equipmentModelId);
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/category/{category}")]
        public async Task<ActionResult<List<Equipment>>> FindByCategory(string category)
        {
            try
            {
                var equipments = await _equipmentService.FindByCategoryAsync(category);
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/status/{status}")]
        public async Task<ActionResult<List<Equipment>>> FindByStatus(string status)
        {
            try
            {
                var equipments = await _equipmentService.FindByStatusAsync(status);
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/systemtype/{systemType}")]
        public async Task<ActionResult<List<Equipment>>> FindBySystemType(string systemType)
        {
            try
            {
                var equipments = await _equipmentService.FindBySystemTypeAsync(systemType);
                return Ok(equipments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }

    // DTO for equipment contract selection
    public class EquipmentForContractDto
    {
        public Guid EquipmentId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SystemType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? InstallationDate { get; set; }
        public string DefaultMaintenanceFrequency { get; set; } = string.Empty;
        public int DefaultMaintenanceFrequencyDays { get; set; }
        public string BrandName { get; set; } = string.Empty;
    }
}