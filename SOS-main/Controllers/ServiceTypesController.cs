using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceTypesController : ControllerBase
    {
        private readonly IServiceTypeDAO _serviceTypeDAO;

        public ServiceTypesController(IServiceTypeDAO serviceTypeDAO)
        {
            _serviceTypeDAO = serviceTypeDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<ServiceType>>> GetAllServiceTypes()
        {
            try
            {
                var serviceTypes = await _serviceTypeDAO.GetAllServiceTypesAsync();
                return Ok(serviceTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceType>> GetServiceTypeById(Guid id)
        {
            try
            {
                var serviceType = await _serviceTypeDAO.GetServiceTypeByIdAsync(id);
                if (serviceType == null)
                {
                    return NotFound($"ServiceType with ID {id} not found");
                }
                return Ok(serviceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ServiceType>> AddServiceType([FromBody] ServiceType serviceType)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addedServiceType = await _serviceTypeDAO.AddServiceTypeAsync(serviceType);
                return CreatedAtAction(nameof(GetServiceTypeById), new { id = addedServiceType.Id }, addedServiceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
