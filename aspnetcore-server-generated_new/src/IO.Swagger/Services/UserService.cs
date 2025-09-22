using IO.Swagger.Models;
using IO.Swagger.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Provides user-related services, including authentication and JWT token generation.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="logger">The logger used for logging user service events.</param>
        /// <param name="jwtSettings">JWT settings used for token generation.</param>
        public UserService(ILogger<UserService> logger, IOptions<JwtSettings> jwtSettings)
        {
            _logger = logger;
            _jwtSettings = jwtSettings.Value;
        }

        /// <summary>
        /// Authenticates the user and generates a JWT token if credentials are valid.
        /// </summary>
        /// <param name="request">The login request containing username and password.</param>
        /// <returns>
        /// A JWT token as a string if authentication succeeds; otherwise, an empty string.
        /// </returns>
        public string LogIn(LoginRequest request)
        {
            // Simple hard-coded authentication example
            _logger.LogInformation("start log in ");
            if (request.Username == "test" && request.Password == "1234")
            {
                var key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);
                var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }

            // Authentication failed
            return string.Empty;
        }
    }
}
