using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineersController : ControllerBase
    {
        private readonly IEngineerDAO _engineerDAO;

        public EngineersController(IEngineerDAO engineerDAO)
        {
            _engineerDAO = engineerDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<Engineer>>> GetAllEngineers()
        {
            try
            {
                var engineers = await _engineerDAO.GetAllEngineersAsync();
                return Ok(engineers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Engineer>> GetEngineerById(Guid id)
        {
            try
            {
                var engineer = await _engineerDAO.GetEngineerByIdAsync(id);
                if (engineer == null)
                {
                    return NotFound($"Engineer with ID {id} not found");
                }
                return Ok(engineer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Engineer>> AddEngineer([FromBody] Engineer engineer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addedEngineer = await _engineerDAO.AddEngineerAsync(engineer);
                return CreatedAtAction(nameof(GetEngineerById), new { id = addedEngineer.Id }, addedEngineer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEngineer(Guid id)
        {
            try
            {
                // Check if engineer exists
                var engineerExists = await _engineerDAO.EngineerExistsAsync(id);
                if (!engineerExists)
                {
                    return NotFound($"Engineer with ID {id} not found");
                }

                // Optional: Check if engineer has any associated contracts before deletion
                var engineerContracts = await _engineerDAO.GetEngineerContractsAsync(id);
                if (engineerContracts.Any())
                {
                    return BadRequest($"Cannot delete engineer. Engineer is responsible for {engineerContracts.Count} contract(s). Please reassign contracts before deletion.");
                }

                // Delete the engineer
                var deleted = await _engineerDAO.DeleteEngineerAsync(id);
                if (!deleted)
                {
                    return StatusCode(500, "Failed to delete engineer");
                }

                return NoContent(); // 204 No Content - successful deletion
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
