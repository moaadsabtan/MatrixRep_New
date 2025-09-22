using IO.Swagger.Models;
using IO.Swagger.Services;
using IO.Swagger.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace IO.Swagger.Controllers
{
    /// <summary>
    /// Controller responsible for arithmetic operations.
    /// </summary>
    [ApiController]
    public class MathApiController : ControllerBase
    {
        private readonly IMathService _mathService;
        private readonly ILogger<MathApiController> _logger;
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="MathApiController"/> class.
        /// </summary>
        /// <param name="mathService">Service to perform math operations.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="jwtSettings">JWT settings from configuration.</param>
        public MathApiController(IMathService mathService, ILogger<MathApiController> logger,
            IOptions<JwtSettings> jwtSettings)
        {
            _mathService = mathService;
            _logger = logger;
            _jwtSettings = jwtSettings.Value;
        }

        /// <summary>
        /// Performs a mathematical operation on two numbers.
        /// </summary>
        /// <param name="body">The math request containing the operation and operands.</param>
        /// <param name="xArithmeticOpID">A required header ID for tracking the arithmetic operation.</param>
        /// <returns>
        /// Returns 200 OK with the result if the operation succeeds.
        /// Returns 400 Bad Request if the operation is invalid or division by zero occurs.
        /// Returns 401 Unauthorized if the user is not authenticated.
        /// </returns>
        [HttpPost]
        [Authorize]
        [Route("/api/math")]
        [ProducesResponseType(typeof(MathResponse), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 400)]
        [ProducesResponseType(typeof(ErrorResponse), 401)]
        public async Task<IActionResult> Calculate([FromBody] MathRequest body, [FromHeader][Required] string xArithmeticOpID)
        {
            var result = await _mathService.CalculateAsync(body.Operation.ToString(), (double)body.X, (double)body.Y, xArithmeticOpID);

            if (result == null)
            {
                return BadRequest(new ErrorResponse { Code = 400, Message = "Invalid operation or division by zero" });
            }

            return Ok(result);
        }
    }
}
