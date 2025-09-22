using IO.Swagger.Models;
using IO.Swagger.Services;
using IO.Swagger.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IO.Swagger.Controllers
{
    /// <summary>
    /// Controller responsible for authentication operations.
    /// </summary>
    [ApiController]
    public class AuthApi : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<AuthApi> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthApi"/> class.
        /// </summary>
        /// <param name="userService">Service to handle user operations.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="jwtSettings">JWT settings options (not used in this example).</param>
        public AuthApi(IUserService userService, ILogger<AuthApi> logger,
            IOptions<JwtSettings> jwtSettings)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token if successful.
        /// </summary>
        /// <param name="request">The login request containing username and password.</param>
        /// <returns>
        /// Returns 200 OK with the JWT token if authentication is successful.
        /// Returns 401 Unauthorized if authentication fails.
        /// </returns>
        [HttpPost]
        [Route("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var token = _userService.LogIn(request);
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            else
            {
                return Ok(token);
            }
        }
    }
}
