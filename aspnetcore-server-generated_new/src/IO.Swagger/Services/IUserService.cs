using IO.Swagger.Models;
using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Defines a contract for user-related operations, such as authentication.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Authenticates a user and returns a JWT token or similar authentication token.
        /// </summary>
        /// <param name="request">The <see cref="LoginRequest"/> containing username and password.</param>
        /// <returns>A string representing the authentication token.</returns>
        string LogIn(LoginRequest request);
    }
}
