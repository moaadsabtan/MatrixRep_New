namespace IO.Swagger.Settings
{
    /// <summary>
    /// Configuration settings for JWT authentication.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// Gets or sets the secret key used to sign JWT tokens.
        /// This should be a strong, randomly generated key and kept secure.
        /// </summary>
        public string SecretKey { get; set; } = null!;
    }
}