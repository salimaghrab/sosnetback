using System;
using BCrypt.Net;
namespace SOS_main.Models.Domaine
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool Approved { get; set; }

        // User can be linked to different entity types using string
        public string UserType { get; set; } // "Employee", "Engineer", "Client"
        public Guid? EmployeeId { get; set; }
        public Guid? EngineerId { get; set; }
        public Guid? ClientId { get; set; }

        // Navigation properties
        public Employee? Employee { get; set; }
        public Engineer? Engineer { get; set; }
        public Client? Client { get; set; }

        public void SetPassword(string password)
        {
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password)
        {
            return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
        }

        // Helper method to get the associated entity ID
        public Guid? GetAssociatedEntityId()
        {
            return UserType?.ToLower() switch
            {
                "employee" => EmployeeId,
                "engineer" => EngineerId,
                "client" => ClientId,
                _ => null
            };
        }

        // Helper method to get the associated entity name
        public string GetAssociatedEntityName()
        {
            return UserType?.ToLower() switch
            {
                "employee" => Employee?.Name ?? "Unknown Employee",
                "engineer" => Engineer?.Name ?? "Unknown Engineer",
                "client" => Client?.Name ?? "Unknown Client",
                _ => "No Associated Entity"
            };
        }
    }
}
