using SOS_main.Models.Business;
using SOS_main.Models.Domaine;

namespace SOS_main.Auth
{
    public class AuthService
    {
        private readonly GereUser _gereUser;
        private readonly TokenService _tokenService;

        public AuthService(GereUser gereUser, TokenService tokenService)
        {
            _gereUser = gereUser;
            _tokenService = tokenService;
        }

        public async Task<string> AuthenticateAsync(string email, string password)
        {
            var user = await _gereUser.GetUserByEmailAsync(email);
            if (user == null || !user.VerifyPassword(password))
            {
                return null; // Invalid credentials
            }

            // Provide both email and role to GenerateToken
            return _tokenService.GenerateToken(user.Email, user.Role);
        }
    }
}