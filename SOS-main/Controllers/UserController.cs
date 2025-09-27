using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using System.Threading.Tasks;
using SOS_main.Auth;
using SOS_main.Models.Business;
using SOS_main.Models.Domaine;
using static SOS_main.Models.Business.GereUser;

namespace GestionflottesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly GereUser _gereUser;
        private readonly TokenService _tokenService;

        public UserController(GereUser gereUser, TokenService tokenService)
        {
            _gereUser = gereUser;
            _tokenService = tokenService;
        }

        #region Request Models
        public class RegisterRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = "User";
            public string EntityType { get; set; } = string.Empty; // "Employee", "Engineer", or "Client"
            public Guid EntityId { get; set; }     // ID of the entity to associate with
        }

        public class LoginRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class UpdateUserRequest
        {
            public string? Email { get; set; }
            public string? Role { get; set; }
            public bool? Approved { get; set; }
            public string? NewEntityType { get; set; }
            public Guid? NewEntityId { get; set; }
        }

        public class AssignEmployeeRequest
        {
            public Guid UserId { get; set; }
            public Guid EmployeeId { get; set; }
        }

        public class AssignEngineerRequest
        {
            public Guid UserId { get; set; }
            public Guid EngineerId { get; set; }
        }

        public class AssignClientRequest
        {
            public Guid UserId { get; set; }
            public Guid ClientId { get; set; }
        }
        #endregion

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] EnhancedRegisterRequest request)
        {
            try
            {
                // Input validation
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { error = "Email and password are required." });
                }

                if (string.IsNullOrWhiteSpace(request.EntityType))
                {
                    return BadRequest(new { error = "Entity type is required." });
                }

                if (request.EntityData == null || string.IsNullOrWhiteSpace(request.EntityData.Name))
                {
                    return BadRequest(new { error = "Entity data with name is required." });
                }

                // Validate email format
                if (!_gereUser.ValidateEmail(request.Email))
                {
                    return BadRequest(new { error = "Invalid email format." });
                }

                // Validate password strength
                if (!_gereUser.ValidatePassword(request.Password))
                {
                    return BadRequest(new { error = "Password must be at least 6 characters long." });
                }

                // Check if user already exists
                var existingUser = await _gereUser.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { error = "User with this email already exists." });
                }

                // Validate entity type
                var validEntityTypes = new[] { "employee", "engineer", "client" };
                if (!validEntityTypes.Contains(request.EntityType.ToLower()))
                {
                    return BadRequest(new { error = "Invalid entity type. Use 'employee', 'engineer', or 'client'." });
                }

                // Entity-specific validation
                switch (request.EntityType.ToLower())
                {
                    case "employee":
                        if (string.IsNullOrWhiteSpace(request.EntityData.Nationality) ||
                            string.IsNullOrWhiteSpace(request.EntityData.DepartmentId))
                        {
                            return BadRequest(new { error = "Nationality and department are required for employees." });
                        }
                        break;
                    case "engineer":
                    case "client":
                        if (string.IsNullOrWhiteSpace(request.EntityData.Code))
                        {
                            return BadRequest(new { error = $"Code is required for {request.EntityType}s." });
                        }
                        break;
                }

                // Create user account with entity
                var userId = await _gereUser.RegisterUserWithEntityAsync(
                    request.Email,
                    request.Password,
                    request.Role,
                    request.EntityType,
                    request.EntityData
                );

                return Ok(new
                {
                    message = "User registered successfully. Please wait for administrator approval.",
                    userId = userId,
                    email = request.Email,
                    entityType = request.EntityType,
                    entityName = request.EntityData.Name,
                    approved = false
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while registering the user.",
                    details = ex.Message
                });
            }
        }
        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            try
            {
                var departments = await _gereUser.GetDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving departments.",
                    details = ex.Message
                });
            }
        }

        // Enhanced request model
        public class EnhancedRegisterRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = "User";
            public string EntityType { get; set; } = string.Empty;
            public EntityRegistrationData EntityData { get; set; } = new();
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { error = "Email and password are required." });
                }

                var user = await _gereUser.GetUserByEmailAsync(request.Email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return Unauthorized(new { error = "Invalid email or password." });
                }

                if (!user.Approved)
                {
                    return Unauthorized(new { error = "Your account is pending approval. Please contact an administrator." });
                }

                var token = _tokenService.GenerateToken(user.Email, user.Role ?? "User");

                // Build response based on user type
                object? associatedEntity = null;

                switch (user.UserType?.ToLower())
                {
                    case "employee":
                        if (user.Employee != null)
                        {
                            associatedEntity = new
                            {
                                Type = "Employee",
                                user.Employee.Id,
                                user.Employee.Name,
                                user.Employee.Nationality,
                                Department = user.Employee.Department?.TypeDepartment
                            };
                        }
                        break;

                    case "engineer":
                        if (user.Engineer != null)
                        {
                            associatedEntity = new
                            {
                                Type = "Engineer",
                                user.Engineer.Id,
                                user.Engineer.Name,
                                user.Engineer.Code,
                                user.Engineer.Specializations,
                                user.Engineer.IsAvailable
                            };
                        }
                        break;

                    case "client":
                        if (user.Client != null)
                        {
                            associatedEntity = new
                            {
                                Type = "Client",
                                user.Client.Id,
                                user.Client.Name,
                                user.Client.Code,
                                user.Client.CompanyName
                            };
                        }
                        break;
                }

                var response = new
                {
                    message = "Login successful.",
                    token,
                    user = new
                    {
                        user.Id,
                        user.Email,
                        user.Role,
                        user.Approved,
                        user.UserType,
                        AssociatedEntity = associatedEntity
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while logging in.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _gereUser.GetAllUsersAsync();

                var usersResponse = users.Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Role,
                    u.Approved,
                    u.UserType,
                    EntityName = u.GetAssociatedEntityName(),
                    EntityId = u.GetAssociatedEntityId()
                });

                return Ok(usersResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving users.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var user = await _gereUser.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                return Ok(new
                {
                    user.Id,
                    user.Email,
                    user.Role,
                    user.Approved,
                    user.UserType,
                    EntityName = user.GetAssociatedEntityName(),
                    EntityId = user.GetAssociatedEntityId(),
                    Employee = user.Employee,
                    Engineer = user.Engineer,
                    Client = user.Client
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving user.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var success = await _gereUser.DeleteUserAsync(id);
                if (success)
                {
                    return Ok(new { message = "User deleted successfully" });
                }
                return NotFound(new { error = "User not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while deleting the user.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("entities-sans-compte")]
        public async Task<IActionResult> GetEntitiesSansCompte([FromQuery] string? entityType = null)
        {
            try
            {
                if (string.IsNullOrEmpty(entityType))
                {
                    var allEntities = await _gereUser.GetAllEntitiesSansCompteAsync();
                    return Ok(allEntities);
                }

                switch (entityType.ToLower())
                {
                    case "employee":
                        var employees = await _gereUser.GetEmployeesSansCompteAsync();
                        return Ok(new { employees });

                    case "engineer":
                        var engineers = await _gereUser.GetEngineersSansCompteAsync();
                        return Ok(new { engineers });

                    case "client":
                        var clients = await _gereUser.GetClientsSansCompteAsync();
                        return Ok(new { clients });

                    default:
                        return BadRequest(new
                        {
                            error = "Invalid entity type. Use 'employee', 'engineer', or 'client'."
                        });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving entities without accounts.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("toggle-approval/{userId}")]
        public async Task<IActionResult> ToggleUserApproval(Guid userId)
        {
            try
            {
                await _gereUser.ToggleUserApprovalAsync(userId);
                var user = await _gereUser.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                return Ok(new
                {
                    message = "User approval status updated successfully.",
                    userId = userId,
                    approved = user.Approved
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while toggling user approval.",
                    details = ex.Message
                });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var existingUser = await _gereUser.GetUserByIdAsync(id);
                if (existingUser == null)
                {
                    return NotFound(new { error = "User not found." });
                }

                // Update only provided fields
                if (!string.IsNullOrWhiteSpace(request.Email))
                {
                    if (!_gereUser.ValidateEmail(request.Email))
                    {
                        return BadRequest(new { error = "Invalid email format." });
                    }
                    existingUser.Email = request.Email;
                }

                if (!string.IsNullOrWhiteSpace(request.Role))
                    existingUser.Role = request.Role;

                if (request.Approved.HasValue)
                    existingUser.Approved = request.Approved.Value;

                // Handle entity reassignment if provided
                if (!string.IsNullOrWhiteSpace(request.NewEntityType) && request.NewEntityId.HasValue)
                {
                    var validEntityTypes = new[] { "employee", "engineer", "client" };
                    if (!validEntityTypes.Contains(request.NewEntityType.ToLower()))
                    {
                        return BadRequest(new { error = "Invalid entity type. Use 'Employee', 'Engineer', or 'Client'." });
                    }

                    // Clear existing associations
                    existingUser.EmployeeId = null;
                    existingUser.EngineerId = null;
                    existingUser.ClientId = null;

                    // Set new association
                    existingUser.UserType = request.NewEntityType;
                    switch (request.NewEntityType.ToLower())
                    {
                        case "employee":
                            existingUser.EmployeeId = request.NewEntityId.Value;
                            break;
                        case "engineer":
                            existingUser.EngineerId = request.NewEntityId.Value;
                            break;
                        case "client":
                            existingUser.ClientId = request.NewEntityId.Value;
                            break;
                    }
                }

                var updated = await _gereUser.UpdateUserAsync(existingUser);
                if (!updated)
                {
                    return StatusCode(500, new
                    {
                        error = "An error occurred while updating the user."
                    });
                }

                return Ok(new
                {
                    message = "User updated successfully.",
                    user = new
                    {
                        existingUser.Id,
                        existingUser.Email,
                        existingUser.Role,
                        existingUser.Approved,
                        existingUser.UserType,
                        EntityName = existingUser.GetAssociatedEntityName()
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while updating the user.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("assign-employee")]
        public async Task<IActionResult> AssignEmployeeToUser([FromBody] AssignEmployeeRequest request)
        {
            try
            {
                var user = await _gereUser.GetUserByIdAsync(request.UserId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                await _gereUser.AssignEmployeeToUserAsync(user, request.EmployeeId);

                return Ok(new
                {
                    message = "User successfully assigned to Employee.",
                    userId = request.UserId,
                    employeeId = request.EmployeeId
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
                    error = "Error assigning employee to user.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("assign-engineer")]
        public async Task<IActionResult> AssignEngineerToUser([FromBody] AssignEngineerRequest request)
        {
            try
            {
                var user = await _gereUser.GetUserByIdAsync(request.UserId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                await _gereUser.AssignEngineerToUserAsync(user, request.EngineerId);

                return Ok(new
                {
                    message = "User successfully assigned to Engineer.",
                    userId = request.UserId,
                    engineerId = request.EngineerId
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
                    error = "Error assigning engineer to user.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("assign-client")]
        public async Task<IActionResult> AssignClientToUser([FromBody] AssignClientRequest request)
        {
            try
            {
                var user = await _gereUser.GetUserByIdAsync(request.UserId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                await _gereUser.AssignClientToUserAsync(user, request.ClientId);

                return Ok(new
                {
                    message = "User successfully assigned to Client.",
                    userId = request.UserId,
                    clientId = request.ClientId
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
                    error = "Error assigning client to user.",
                    details = ex.Message
                });
            }
        }

        // Additional endpoints for specific entity type retrievals
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetUserByEmployeeId(Guid employeeId)
        {
            try
            {
                var user = await _gereUser.GetUserByEmployeeIdAsync(employeeId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found for this employee" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving user by employee ID.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-engineer/{engineerId}")]
        public async Task<IActionResult> GetUserByEngineerId(Guid engineerId)
        {
            try
            {
                var user = await _gereUser.GetUserByEngineerIdAsync(engineerId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found for this engineer" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving user by engineer ID.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("by-client/{clientId}")]
        public async Task<IActionResult> GetUserByClientId(Guid clientId)
        {
            try
            {
                var user = await _gereUser.GetUserByClientIdAsync(clientId);
                if (user == null)
                {
                    return NotFound(new { error = "User not found for this client" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error retrieving user by client ID.",
                    details = ex.Message
                });
            }
        }
    }
}