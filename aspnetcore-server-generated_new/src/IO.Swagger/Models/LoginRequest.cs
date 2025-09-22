namespace IO.Swagger.Models
{
    /// <summary>
    /// Represents a request payload for logging in a user.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Gets or sets the username of the user.
        /// </summary>
        public string Username { get; set; } = null!;

        /// <summary>
        /// Gets or sets the password of the user.
        /// </summary>
        public string Password { get; set; } = null!;
    }
}
