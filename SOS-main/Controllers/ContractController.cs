using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Business;
using SOS_main.Models.Domaine;
using System.ComponentModel.DataAnnotations;

namespace SOS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractController : ControllerBase
    {
        private readonly GereContract _gereContract;

        public ContractController(GereContract gereContract)
        {
            _gereContract = gereContract;
        }

        #region Request Models
        public class CreateContractRequest
        {
            public string? ContractNumber { get; set; }
            [Required]
            public Guid SiteId { get; set; }
            public Guid? ResponsibleEngineerId { get; set; }
            [Required]
            public DateTime StartDate { get; set; }
            [Required]
            public DateTime EndDate { get; set; }
            [Required]
            public int DurationYears { get; set; }
            public string Status { get; set; } = "Active";
            public decimal? ContractValue { get; set; }
            public string Currency { get; set; } = "QAR";
        }

        public class CreateContractWithSiteRequest
        {
            public string? ContractNumber { get; set; }
            public Guid? ResponsibleEngineerId { get; set; }
            [Required]
            public DateTime StartDate { get; set; }
            [Required]
            public DateTime EndDate { get; set; }
            [Required]
            public int DurationYears { get; set; }
            public string Status { get; set; } = "Active";
            public decimal? ContractValue { get; set; }
            public string Currency { get; set; } = "QAR";

            // Site information
            [Required]
            public string SiteName { get; set; } = string.Empty;
            [Required]
            public string ClientName { get; set; } = string.Empty;
            [Required]
            public string Location { get; set; } = string.Empty;
        }

        public class UpdateContractRequest
        {
            public string? ContractNumber { get; set; }
            public Guid? SiteId { get; set; }
            public Guid? ResponsibleEngineerId { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public int? DurationYears { get; set; }
            public string? Status { get; set; }
            public decimal? ContractValue { get; set; }
            public string? Currency { get; set; }
        }

        public class AddEquipmentRequest
        {
            [Required]
            public Guid EquipmentId { get; set; }
            public string? Notes { get; set; }
        }

        public class UpdateEquipmentFrequencyRequest
        {
            [Required]
            public Guid EquipmentId { get; set; }
            [Required]
            public string Frequency { get; set; } = string.Empty;
            [Required]
            [Range(1, int.MaxValue)]
            public int FrequencyDays { get; set; }
        }
        #endregion

        #region Basic Contract Operations

        [HttpGet]
        public async Task<IActionResult> GetAllContracts()
        {
            try
            {
                var contracts = await _gereContract.GetAllContractsAsync();
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContractById(Guid id)
        {
            try
            {
                var contract = await _gereContract.GetContractByIdAsync(id);
                if (contract == null)
                {
                    return NotFound(new { error = "Contract not found" });
                }

                return Ok(contract);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contract.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request, [FromQuery] bool generateMaintenance = true)
        {
            try
            {
                // Add comprehensive logging
                Console.WriteLine($"=== CONTRACT CREATION DEBUG START ===");
                Console.WriteLine($"Request received: {System.Text.Json.JsonSerializer.Serialize(request)}");
                Console.WriteLine($"Generate Maintenance: {generateMaintenance}");

                // Validate request object first
                if (request == null)
                {
                    Console.WriteLine("ERROR: Request is null");
                    return BadRequest(new { error = "Request body is required" });
                }

                // Validate required fields manually
                var validationErrors = new List<string>();

                if (request.SiteId == Guid.Empty)
                    validationErrors.Add("SiteId is required and cannot be empty");

                if (request.StartDate == default(DateTime))
                    validationErrors.Add("StartDate is required");

                if (request.EndDate == default(DateTime))
                    validationErrors.Add("EndDate is required");

                if (request.StartDate >= request.EndDate)
                    validationErrors.Add("EndDate must be after StartDate");

                if (request.DurationYears <= 0)
                    validationErrors.Add("DurationYears must be greater than 0");

                if (validationErrors.Any())
                {
                    Console.WriteLine($"VALIDATION ERRORS: {string.Join(", ", validationErrors)}");
                    return BadRequest(new { error = "Validation failed", details = validationErrors });
                }

                Console.WriteLine("Request validation passed");

                // Create contract object
                var contract = new Contract
                {
                    ContractNumber = request.ContractNumber,
                    SiteId = request.SiteId,
                    ResponsibleEngineerId = request.ResponsibleEngineerId,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    DurationYears = request.DurationYears,
                    Status = request.Status ?? "Active",
                    ContractValue = request.ContractValue,
                    Currency = request.Currency ?? "QAR"
                };

                Console.WriteLine($"Contract object created: {System.Text.Json.JsonSerializer.Serialize(contract)}");

                // Check if _gereContract is null
                if (_gereContract == null)
                {
                    Console.WriteLine("ERROR: _gereContract service is null");
                    return StatusCode(500, new { error = "Contract service not initialized" });
                }

                Console.WriteLine("About to call _gereContract.CreateContractAsync");

                // Call the service method
                var result = await _gereContract.CreateContractAsync(contract, generateMaintenance);

                Console.WriteLine($"Service call completed successfully");
                Console.WriteLine($"Result: Contract ID = {result.Contract?.Id}, Maintenance Generated = {result.MaintenanceGenerated}");

                var response = new
                {
                    message = "Contract created successfully.",
                    contract = result.Contract,
                    maintenanceGenerated = result.MaintenanceGenerated,
                    maintenanceCount = result.MaintenanceCount
                };

                // Add maintenance generation error to response if it occurred
                if (!string.IsNullOrEmpty(result.MaintenanceGenerationError))
                {
                    Console.WriteLine($"Maintenance generation warning: {result.MaintenanceGenerationError}");
                    return CreatedAtAction(
                        nameof(GetContractById),
                        new { id = result.Contract.Id },
                        new
                        {
                            response.message,
                            response.contract,
                            response.maintenanceGenerated,
                            response.maintenanceCount,
                            maintenanceWarning = result.MaintenanceGenerationError
                        });
                }

                Console.WriteLine($"=== CONTRACT CREATION DEBUG END - SUCCESS ===");

                return CreatedAtAction(
                    nameof(GetContractById),
                    new { id = result.Contract.Id },
                    response);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ARGUMENT EXCEPTION: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GENERAL EXCEPTION: {ex.Message}");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    Console.WriteLine($"Inner Stack Trace: {ex.InnerException.StackTrace}");
                }

                return StatusCode(500, new
                {
                    error = "Error creating contract.",
                    details = ex.Message,
                    type = ex.GetType().Name,
                    innerError = ex.InnerException?.Message
                });
            }
        }
        [HttpPost("create-with-site")]
        public async Task<IActionResult> CreateContractWithSite([FromBody] CreateContractWithSiteRequest request, [FromQuery] bool generateMaintenance = true)
        {
            try
            {
                var site = new Site
                {
                    SiteName = request.SiteName,
                    ClientName = request.ClientName,
                    Location = request.Location
                };

                var contract = new Contract
                {
                    ContractNumber = request.ContractNumber,
                    ResponsibleEngineerId = request.ResponsibleEngineerId,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    DurationYears = request.DurationYears,
                    Status = request.Status,
                    ContractValue = request.ContractValue,
                    Currency = request.Currency
                };

                var result = await _gereContract.CreateContractWithSiteAsync(contract, site, generateMaintenance);

                var response = new
                {
                    message = "Contract and site created successfully.",
                    contract = result.Contract,
                    maintenanceGenerated = result.MaintenanceGenerated,
                    maintenanceCount = result.MaintenanceCount
                };

                // Add maintenance generation error to response if it occurred
                if (!string.IsNullOrEmpty(result.MaintenanceGenerationError))
                {
                    return CreatedAtAction(
                        nameof(GetContractById),
                        new { id = result.Contract.Id },
                        new
                        {
                            response.message,
                            response.contract,
                            response.maintenanceGenerated,
                            response.maintenanceCount,
                            maintenanceWarning = result.MaintenanceGenerationError
                        });
                }

                return CreatedAtAction(
                    nameof(GetContractById),
                    new { id = result.Contract.Id },
                    response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error creating contract with site.",
                    details = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContract(Guid id, [FromBody] UpdateContractRequest request)
        {
            try
            {
                var existingContract = await _gereContract.GetContractByIdAsync(id);
                if (existingContract == null)
                {
                    return NotFound(new { error = "Contract not found" });
                }

                // Update only provided fields
                if (!string.IsNullOrEmpty(request.ContractNumber))
                    existingContract.ContractNumber = request.ContractNumber;

                if (request.SiteId.HasValue)
                    existingContract.SiteId = request.SiteId.Value;

                if (request.ResponsibleEngineerId.HasValue)
                    existingContract.ResponsibleEngineerId = request.ResponsibleEngineerId;

                if (request.StartDate.HasValue)
                    existingContract.StartDate = request.StartDate.Value;

                if (request.EndDate.HasValue)
                    existingContract.EndDate = request.EndDate.Value;

                if (request.DurationYears.HasValue)
                    existingContract.DurationYears = request.DurationYears.Value;

                if (!string.IsNullOrEmpty(request.Status))
                    existingContract.Status = request.Status;

                if (request.ContractValue.HasValue)
                    existingContract.ContractValue = request.ContractValue;

                if (!string.IsNullOrEmpty(request.Currency))
                    existingContract.Currency = request.Currency;

                var updatedContract = await _gereContract.UpdateContractAsync(existingContract);

                return Ok(new
                {
                    message = "Contract updated successfully.",
                    contract = updatedContract
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error updating contract.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(Guid id)
        {
            try
            {
                var success = await _gereContract.DeleteContractAsync(id);
                if (!success)
                {
                    return NotFound(new { error = "Contract not found" });
                }

                return Ok(new { message = "Contract deleted successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error deleting contract.",
                    details = ex.Message
                });
            }
        }

        #endregion

        #region Contract Queries

        [HttpGet("by-site/{siteId}")]
        public async Task<IActionResult> GetContractsBySite(Guid siteId)
        {
            try
            {
                var contracts = await _gereContract.GetContractsBySiteAsync(siteId);
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts by site.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-engineer/{engineerId}")]
        public async Task<IActionResult> GetContractsByEngineer(Guid engineerId)
        {
            try
            {
                var contracts = await _gereContract.GetContractsByEngineerAsync(engineerId);
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts by engineer.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveContracts()
        {
            try
            {
                var contracts = await _gereContract.GetActiveContractsAsync();
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving active contracts.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredContracts()
        {
            try
            {
                var contracts = await _gereContract.GetExpiredContractsAsync();
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving expired contracts.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("nearing-expiry")]
        public async Task<IActionResult> GetContractsNearingExpiry([FromQuery] int days = 30)
        {
            try
            {
                if (days <= 0)
                {
                    return BadRequest(new { error = "Days must be greater than 0." });
                }

                var contracts = await _gereContract.GetContractsNearingExpiryAsync(days);
                return Ok(contracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts nearing expiry.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-status/{status}")]
        public async Task<IActionResult> GetContractsByStatus(string status)
        {
            try
            {
                var contracts = await _gereContract.GetContractsByStatusAsync(status);
                return Ok(contracts);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts by status.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetContractsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var contracts = await _gereContract.GetContractsByDateRangeAsync(startDate, endDate);
                return Ok(contracts);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contracts by date range.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetContractAnalytics()
        {
            try
            {
                var analytics = await _gereContract.GetContractAnalyticsAsync();
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contract analytics.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("generate-contract-number")]
        public async Task<IActionResult> GenerateContractNumber()
        {
            try
            {
                var contractNumber = await _gereContract.GenerateContractNumberAsync();
                return Ok(new { contractNumber });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error generating contract number.",
                    details = ex.Message
                });
            }
        }

        #endregion

        #region Contract Equipment Management

        [HttpGet("{contractId}/equipments")]
        public async Task<IActionResult> GetContractEquipments(Guid contractId)
        {
            try
            {
                var equipments = await _gereContract.GetContractEquipmentsAsync(contractId);
                return Ok(equipments);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving contract equipments.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("{contractId}/equipments")]
        public async Task<IActionResult> AddEquipmentToContract(Guid contractId, [FromBody] AddEquipmentRequest request)
        {
            try
            {
                var success = await _gereContract.AddEquipmentToContractAsync(contractId, request.EquipmentId, request.Notes);
                if (!success)
                {
                    return BadRequest(new { error = "Equipment is already assigned to this contract or doesn't exist." });
                }

                return Ok(new
                {
                    message = "Equipment added to contract successfully.",
                    contractId,
                    equipmentId = request.EquipmentId
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error adding equipment to contract.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("{contractId}/equipments/add-with-maintenance")]
        public async Task<IActionResult> AddEquipmentToContractWithMaintenance(
            Guid contractId,
            [FromBody] AddEquipmentRequest request,
            [FromQuery] bool generateMaintenance = true)
        {
            try
            {
                var result = await _gereContract.AddEquipmentToContractWithMaintenanceAsync(
                    contractId,
                    request.EquipmentId,
                    request.Notes,
                    generateMaintenance);

                if (!result.EquipmentAdded)
                {
                    return BadRequest(new { error = "Equipment is already assigned to this contract or doesn't exist." });
                }

                var response = new
                {
                    message = "Equipment added to contract successfully.",
                    contractId,
                    equipmentId = request.EquipmentId,
                    maintenanceGenerated = result.MaintenanceGenerated,
                    maintenanceCount = result.MaintenanceCount
                };

                // Add maintenance generation error to response if it occurred
                if (!string.IsNullOrEmpty(result.MaintenanceGenerationError))
                {
                    return Ok(new
                    {
                        response.message,
                        response.contractId,
                        response.equipmentId,
                        response.maintenanceGenerated,
                        response.maintenanceCount,
                        maintenanceWarning = result.MaintenanceGenerationError
                    });
                }

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error adding equipment to contract.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete("{contractId}/equipments/{equipmentId}")]
        public async Task<IActionResult> RemoveEquipmentFromContract(Guid contractId, Guid equipmentId)
        {
            try
            {
                var success = await _gereContract.RemoveEquipmentFromContractAsync(contractId, equipmentId);
                if (!success)
                {
                    return NotFound(new { error = "Equipment assignment not found." });
                }

                return Ok(new
                {
                    message = "Equipment removed from contract successfully.",
                    contractId,
                    equipmentId
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error removing equipment from contract.",
                    details = ex.Message
                });
            }
        }

        [HttpPut("{contractId}/equipments/frequency")]
        public async Task<IActionResult> UpdateEquipmentFrequency(Guid contractId, [FromBody] UpdateEquipmentFrequencyRequest request, [FromQuery] bool regenerateMaintenance = false)
        {
            try
            {
                var success = await _gereContract.UpdateContractEquipmentFrequencyAsync(
                    contractId,
                    request.EquipmentId,
                    request.Frequency,
                    request.FrequencyDays);

                if (!success)
                {
                    return NotFound(new { error = "Equipment assignment not found." });
                }

                var response = new
                {
                    message = "Equipment maintenance frequency updated successfully.",
                    contractId,
                    equipmentId = request.EquipmentId,
                    frequency = request.Frequency,
                    frequencyDays = request.FrequencyDays
                };

                // Optionally regenerate maintenance if requested
                if (regenerateMaintenance)
                {
                    try
                    {
                        var maintenanceGenerated = await _gereContract.RegenerateMaintenanceForContractAsync(contractId);
                        var maintenanceRecords = await _gereContract.GetContractMaintenanceScheduleAsync(contractId);

                        return Ok(new
                        {
                            response.message,
                            response.contractId,
                            response.equipmentId,
                            response.frequency,
                            response.frequencyDays,
                            maintenanceRegenerated = maintenanceGenerated,
                            maintenanceCount = maintenanceRecords.Count
                        });
                    }
                    catch (Exception maintenanceEx)
                    {
                        return Ok(new
                        {
                            response.message,
                            response.contractId,
                            response.equipmentId,
                            response.frequency,
                            response.frequencyDays,
                            maintenanceWarning = $"Frequency updated but maintenance regeneration failed: {maintenanceEx.Message}"
                        });
                    }
                }

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error updating equipment frequency.",
                    details = ex.Message
                });
            }
        }

        #endregion

        #region Maintenance Management

        [HttpPost("{contractId}/generate-maintenance")]
        public async Task<IActionResult> GenerateMaintenanceForContract(Guid contractId)
        {
            try
            {
                var success = await _gereContract.GenerateMaintenanceForContractAsync(contractId);

                if (!success)
                {
                    return BadRequest(new { error = "Failed to generate maintenance schedule. Contract may not exist or have no equipment assigned." });
                }

                var maintenanceRecords = await _gereContract.GetContractMaintenanceScheduleAsync(contractId);

                return Ok(new
                {
                    message = "Maintenance schedule generated successfully.",
                    contractId,
                    maintenanceCount = maintenanceRecords.Count,
                    maintenanceRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error generating maintenance schedule.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("{contractId}/regenerate-maintenance")]
        public async Task<IActionResult> RegenerateMaintenanceForContract(Guid contractId)
        {
            try
            {
                var success = await _gereContract.RegenerateMaintenanceForContractAsync(contractId);

                if (!success)
                {
                    return BadRequest(new { error = "Failed to regenerate maintenance schedule. Contract may not exist or have no equipment assigned." });
                }

                var maintenanceRecords = await _gereContract.GetContractMaintenanceScheduleAsync(contractId);

                return Ok(new
                {
                    message = "Maintenance schedule regenerated successfully.",
                    contractId,
                    maintenanceCount = maintenanceRecords.Count,
                    maintenanceRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error regenerating maintenance schedule.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("{contractId}/maintenance-schedule")]
        public async Task<IActionResult> GetContractMaintenanceSchedule(Guid contractId)
        {
            try
            {
                var maintenanceRecords = await _gereContract.GetContractMaintenanceScheduleAsync(contractId);

                return Ok(new
                {
                    contractId,
                    maintenanceCount = maintenanceRecords.Count,
                    maintenanceRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving maintenance schedule.",
                    details = ex.Message
                });
            }
        }

        #endregion
    }
}