using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractServicesController : ControllerBase
    {
        private readonly IContractServiceDAO _contractServiceDAO;

        public ContractServicesController(IContractServiceDAO contractServiceDAO)
        {
            _contractServiceDAO = contractServiceDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<ContractService>>> GetAllContractServices()
        {
            try
            {
                var contractServices = await _contractServiceDAO.GetAllContractServicesAsync();
                return Ok(contractServices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractService>> GetContractServiceById(Guid id)
        {
            try
            {
                var contractService = await _contractServiceDAO.GetContractServiceByIdAsync(id);
                if (contractService == null)
                {
                    return NotFound($"ContractService with ID {id} not found");
                }
                return Ok(contractService);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ContractService>> AddContractService([FromBody] ContractService contractService)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addedContractService = await _contractServiceDAO.AddContractServiceAsync(contractService);
                return CreatedAtAction(nameof(GetContractServiceById), new { id = addedContractService.Id }, addedContractService);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Additional endpoints specific to ContractService
        [HttpGet("by-contract/{contractId}")]
        public async Task<ActionResult<List<ContractService>>> GetServicesByContract(Guid contractId)
        {
            try
            {
                var contractServices = await _contractServiceDAO.GetServicesByContractAsync(contractId);
                return Ok(contractServices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("by-service-type/{serviceTypeId}")]
        public async Task<ActionResult<List<ContractService>>> GetContractsByServiceType(Guid serviceTypeId)
        {
            try
            {
                var contractServices = await _contractServiceDAO.GetContractsByServiceTypeAsync(serviceTypeId);
                return Ok(contractServices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    
    
    }
}
