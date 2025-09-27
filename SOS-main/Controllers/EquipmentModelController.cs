using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Buisness;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentModelController : ControllerBase
    {
        private readonly IEquipmentModelDAO _equipmentModelService;

        public EquipmentModelController(IEquipmentModelDAO equipmentModelService)
        {
            _equipmentModelService = equipmentModelService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var models = await _equipmentModelService.GetAllEquipmentModelsAsync();
                return Ok(models);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving equipment models.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var model = await _equipmentModelService.GetEquipmentModelByIdAsync(id);
                if (model == null)
                    return NotFound(new { message = "Equipment model not found." });
                return Ok(model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving equipment model.", details = ex.Message });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] EquipmentModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Set defaults for maintenance if not provided
                if (string.IsNullOrEmpty(model.MaintenanceFrequency))
                    model.MaintenanceFrequency = "Quarterly";
                if (model.MaintenanceFrequencyDays == 0)
                    model.MaintenanceFrequencyDays = 90;

                var addedModel = await _equipmentModelService.AddEquipmentModelAsync(model);
                return CreatedAtAction(nameof(GetById), new { id = addedModel.Id }, addedModel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating equipment model.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EquipmentModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (id != model.Id)
                    return BadRequest("Equipment model ID mismatch");

                var exists = await _equipmentModelService.EquipmentModelExistsAsync(id);
                if (!exists)
                    return NotFound(new { message = "Equipment model not found." });

                var updatedModel = await _equipmentModelService.UpdateEquipmentModelAsync(model);
                return Ok(updatedModel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating equipment model.", details = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _equipmentModelService.DeleteEquipmentModelAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Equipment model not found or delete failed." });

                return Ok(new { message = "Equipment model deleted successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting equipment model.", details = ex.Message });
            }
        }

        // Additional endpoints for maintenance frequency management
        [HttpGet("brand/{brandId}")]
        public async Task<IActionResult> GetByBrand(Guid brandId)
        {
            try
            {
                var models = await _equipmentModelService.GetEquipmentModelsByBrandAsync(brandId);
                return Ok(models);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving equipment models by brand.", details = ex.Message });
            }
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            try
            {
                var models = await _equipmentModelService.GetEquipmentModelsByCategoryAsync(category);
                return Ok(models);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving equipment models by category.", details = ex.Message });
            }
        }
        [HttpPut("{id}/maintenance-frequency")]
        public async Task<IActionResult> UpdateMaintenanceFrequency(Guid id, [FromBody] UpdateMaintenanceFrequencyRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var exists = await _equipmentModelService.EquipmentModelExistsAsync(id);
                if (!exists)
                    return NotFound(new { message = "Equipment model not found." });

                var updated = await _equipmentModelService.UpdateMaintenanceFrequencyAsync(
                    id,
                    request.Frequency,
                    request.FrequencyDays);

                if (updated)
                    return Ok(new { message = "Maintenance frequency updated successfully." });

                return BadRequest(new { message = "Failed to update maintenance frequency." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating maintenance frequency.", details = ex.Message });
            }
        }

    }

    // Request DTO for maintenance frequency updates
    public class UpdateMaintenanceFrequencyRequest
    {
        public string Frequency { get; set; } = "Quarterly";
        public int FrequencyDays { get; set; } = 90;
    }
}

