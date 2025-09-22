using IO.Swagger.Models;
using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Defines a contract for performing arithmetic operations.
    /// </summary>
    public interface IMathService
    {
        /// <summary>
        /// Performs the specified arithmetic operation asynchronously on two numeric values.
        /// </summary>
        /// <param name="operation">The arithmetic operation to perform (e.g., "add", "subtract", "multiply", "divide").</param>
        /// <param name="x">The first numeric operand.</param>
        /// <param name="y">The second numeric operand.</param>
        /// <param name="requestId">A unique identifier for tracking the request.</param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation, containing a <see cref="MathResponse"/> 
        /// with the result of the calculation, or null if the operation is invalid.
        /// </returns>
        Task<MathResponse?> CalculateAsync(string operation, double x, double y, string requestId);
    }
}
