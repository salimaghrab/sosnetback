using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Buisness;
using SOS_main.Models.Domaine;
using System.ComponentModel.DataAnnotations;

namespace GestionflottesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly GereClient _gereClient;

        public ClientController(GereClient gereClient)
        {
            _gereClient = gereClient;
        }

        #region Request/Response Models
        public class CreateClientRequest
        {
            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [MaxLength(20)]
            public string? Code { get; set; }

            [EmailAddress]
            [MaxLength(255)]
            public string? Email { get; set; }

            [MaxLength(50)]
            public string? Phone { get; set; }

            [MaxLength(200)]
            public string? Address { get; set; }

            [MaxLength(100)]
            public string? CompanyName { get; set; }

            public bool IsActive { get; set; } = true;
        }

        public class UpdateClientRequest
        {
            [MaxLength(100)]
            public string? Name { get; set; }

            [MaxLength(20)]
            public string? Code { get; set; }

            [EmailAddress]
            [MaxLength(255)]
            public string? Email { get; set; }

            [MaxLength(50)]
            public string? Phone { get; set; }

            [MaxLength(200)]
            public string? Address { get; set; }

            [MaxLength(100)]
            public string? CompanyName { get; set; }

            public bool? IsActive { get; set; }
        }

        public class BulkUpdateStatusRequest
        {
            [Required]
            public List<Guid> ClientIds { get; set; } = new();

            [Required]
            public bool IsActive { get; set; }
        }

        public class ClientResponse
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? Address { get; set; }
            public string? CompanyName { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public int ContractsCount { get; set; }
        }

        public class GenerateCodeRequest
        {
            [Required]
            [MaxLength(100)]
            public string BaseName { get; set; } = string.Empty;
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> GetAllClients([FromQuery] bool? activeOnly = null)
        {
            try
            {
                List<Client> clients;

                if (activeOnly == true)
                {
                    clients = await _gereClient.GetActiveClientsAsync();
                }
                else
                {
                    clients = await _gereClient.GetAllClientsAsync();
                }

                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Clients retrieved successfully.",
                    data = response,
                    count = response.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving clients.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetClientsPages(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var (clients, totalCount) = await _gereClient.GetClientsPagedAsync(
                    pageNumber, pageSize, searchTerm, isActive);

                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Clients retrieved successfully.",
                    data = response,
                    pagination = new
                    {
                        currentPage = pageNumber,
                        pageSize,
                        totalCount,
                        totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                        hasNextPage = pageNumber * pageSize < totalCount,
                        hasPreviousPage = pageNumber > 1
                    }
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
                    error = "Error retrieving clients.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(Guid id)
        {
            try
            {
                var client = await _gereClient.GetClientByIdAsync(id);
                if (client == null)
                {
                    return NotFound(new { error = "Client not found." });
                }

                return Ok(new
                {
                    message = "Client retrieved successfully.",
                    data = MapToResponse(client)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving client.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-code/{code}")]
        public async Task<IActionResult> GetClientByCode(string code)
        {
            try
            {
                var client = await _gereClient.GetClientByCodeAsync(code);
                if (client == null)
                {
                    return NotFound(new { error = "Client not found." });
                }

                return Ok(new
                {
                    message = "Client retrieved successfully.",
                    data = MapToResponse(client)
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
                    error = "Error retrieving client.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-email/{email}")]
        public async Task<IActionResult> GetClientByEmail(string email)
        {
            try
            {
                var client = await _gereClient.GetClientByEmailAsync(email);
                if (client == null)
                {
                    return NotFound(new { error = "Client not found." });
                }

                return Ok(new
                {
                    message = "Client retrieved successfully.",
                    data = MapToResponse(client)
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
                    error = "Error retrieving client.",
                    details = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] CreateClientRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        error = "Invalid input data.",
                        details = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                    });
                }

                var client = new Client
                {
                    Name = request.Name,
                    Code = request.Code ?? await _gereClient.GenerateUniqueClientCodeAsync(request.Name),
                    Email = request.Email,
                    Phone = request.Phone,
                    Address = request.Address,
                    CompanyName = request.CompanyName,
                    IsActive = request.IsActive
                };

                var success = await _gereClient.AddClientAsync(client);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to create client." });
                }

                return CreatedAtAction(
                    nameof(GetClientById),
                    new { id = client.Id },
                    new
                    {
                        message = "Client created successfully.",
                        data = MapToResponse(client)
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
                    error = "Error creating client.",
                    details = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(Guid id, [FromBody] UpdateClientRequest request)
        {
            try
            {
                var existingClient = await _gereClient.GetClientByIdAsync(id);
                if (existingClient == null)
                {
                    return NotFound(new { error = "Client not found." });
                }

                // Update only provided fields
                if (!string.IsNullOrEmpty(request.Name))
                    existingClient.Name = request.Name;

                if (!string.IsNullOrEmpty(request.Code))
                    existingClient.Code = request.Code;

                if (request.Email != null)
                    existingClient.Email = string.IsNullOrEmpty(request.Email) ? null : request.Email;

                if (request.Phone != null)
                    existingClient.Phone = string.IsNullOrEmpty(request.Phone) ? null : request.Phone;

                if (request.Address != null)
                    existingClient.Address = string.IsNullOrEmpty(request.Address) ? null : request.Address;

                if (request.CompanyName != null)
                    existingClient.CompanyName = string.IsNullOrEmpty(request.CompanyName) ? null : request.CompanyName;

                if (request.IsActive.HasValue)
                    existingClient.IsActive = request.IsActive.Value;

                var success = await _gereClient.UpdateClientAsync(existingClient);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to update client." });
                }

                return Ok(new
                {
                    message = "Client updated successfully.",
                    data = MapToResponse(existingClient)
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
                    error = "Error updating client.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(Guid id)
        {
            try
            {
                var clientExists = await _gereClient.ClientExistsByIdAsync(id);
                if (!clientExists)
                {
                    return NotFound(new { error = "Client not found." });
                }

                var success = await _gereClient.DeleteClientAsync(id);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to delete client." });
                }

                return Ok(new { message = "Client deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error deleting client.",
                    details = ex.Message
                });
            }
        }

        [HttpPatch("{id}/soft-delete")]
        public async Task<IActionResult> SoftDeleteClient(Guid id)
        {
            try
            {
                var clientExists = await _gereClient.ClientExistsByIdAsync(id);
                if (!clientExists)
                {
                    return NotFound(new { error = "Client not found." });
                }

                var success = await _gereClient.SoftDeleteClientAsync(id);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to deactivate client." });
                }

                return Ok(new { message = "Client deactivated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error deactivating client.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("search/by-name")]
        public async Task<IActionResult> SearchClientsByName([FromQuery] string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return BadRequest(new { error = "Search name is required." });
                }

                var clients = await _gereClient.SearchClientsByNameAsync(name);
                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Clients search completed successfully.",
                    data = response,
                    count = response.Count,
                    searchTerm = name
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
                    error = "Error searching clients.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("search/by-company")]
        public async Task<IActionResult> SearchClientsByCompany([FromQuery] string companyName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(companyName))
                {
                    return BadRequest(new { error = "Company name is required." });
                }

                var clients = await _gereClient.SearchClientsByCompanyAsync(companyName);
                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Clients search completed successfully.",
                    data = response,
                    count = response.Count,
                    searchTerm = companyName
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
                    error = "Error searching clients.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetClientStatistics()
        {
            try
            {
                var totalClients = await _gereClient.GetTotalClientsCountAsync();
                var activeClients = await _gereClient.GetActiveClientsCountAsync();
                var recentClients = await _gereClient.GetRecentlyCreatedClientsAsync(5);

                return Ok(new
                {
                    message = "Client statistics retrieved successfully.",
                    data = new
                    {
                        totalClients,
                        activeClients,
                        inactiveClients = totalClients - activeClients,
                        recentClients = recentClients.Select(MapToResponse).ToList()
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving client statistics.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentClients([FromQuery] int count = 10)
        {
            try
            {
                var clients = await _gereClient.GetRecentlyCreatedClientsAsync(count);
                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Recent clients retrieved successfully.",
                    data = response,
                    count = response.Count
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
                    error = "Error retrieving recent clients.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("created-between")]
        public async Task<IActionResult> GetClientsCreatedBetween(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                var clients = await _gereClient.GetClientsCreatedBetweenAsync(startDate, endDate);
                var response = clients.Select(MapToResponse).ToList();

                return Ok(new
                {
                    message = "Clients retrieved successfully.",
                    data = response,
                    count = response.Count,
                    period = new { startDate, endDate }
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
                    error = "Error retrieving clients by date range.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("bulk-update-status")]
        public async Task<IActionResult> BulkUpdateClientStatus([FromBody] BulkUpdateStatusRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        error = "Invalid input data.",
                        details = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                    });
                }

                var success = await _gereClient.BulkUpdateClientStatusAsync(request.ClientIds, request.IsActive);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to update client statuses." });
                }

                return Ok(new
                {
                    message = $"Successfully updated {request.ClientIds.Count} clients to {(request.IsActive ? "active" : "inactive")} status.",
                    updatedCount = request.ClientIds.Count,
                    isActive = request.IsActive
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
                    error = "Error updating client statuses.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete("bulk-delete")]
        public async Task<IActionResult> BulkDeleteClients([FromBody] List<Guid> clientIds)
        {
            try
            {
                if (clientIds == null || !clientIds.Any())
                {
                    return BadRequest(new { error = "Client IDs are required." });
                }

                var success = await _gereClient.BulkDeleteClientsAsync(clientIds);

                if (!success)
                {
                    return StatusCode(500, new { error = "Failed to delete clients." });
                }

                return Ok(new
                {
                    message = $"Successfully deleted {clientIds.Count} clients.",
                    deletedCount = clientIds.Count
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
                    error = "Error deleting clients.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("generate-code")]
        public async Task<IActionResult> GenerateClientCode([FromBody] GenerateCodeRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        error = "Invalid input data.",
                        details = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                    });
                }

                if (string.IsNullOrWhiteSpace(request.BaseName))
                {
                    return BadRequest(new { error = "Base name is required." });
                }

                var code = await _gereClient.GenerateUniqueClientCodeAsync(request.BaseName);

                return Ok(new
                {
                    message = "Client code generated successfully.",
                    data = new { code, baseName = request.BaseName }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error generating client code.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateClient([FromBody] Client client)
        {
            try
            {
                var validationResult = await _gereClient.ValidateClientAsync(client);

                return Ok(new
                {
                    message = "Client validation completed.",
                    isValid = validationResult.IsValid,
                    errors = validationResult.Errors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error validating client.",
                    details = ex.Message
                });
            }
        }

        #region Helper Methods
        private ClientResponse MapToResponse(Client client)
        {
            return new ClientResponse
            {
                Id = client.Id,
                Name = client.Name,
                Code = client.Code,
                Email = client.Email,
                Phone = client.Phone,
                Address = client.Address,
                CompanyName = client.CompanyName,
                IsActive = client.IsActive,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt,
                ContractsCount = client.Contracts?.Count ?? 0
            };
        }
        #endregion
    }
}