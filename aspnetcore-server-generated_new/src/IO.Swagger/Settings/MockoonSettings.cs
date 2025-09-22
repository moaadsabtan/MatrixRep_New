namespace IO.Swagger.Settings
{
    /// <summary>
    /// Configuration settings for connecting to the Mockoon mock API server.
    /// </summary>
    public class MockoonSettings
    {
        /// <summary>
        /// Gets or sets the base URL of the Mockoon server.
        /// Default is "http://mockoon:3000".
        /// </summary>
        public string BaseUrl { get; set; } = "http://mockoon:3000";
    }
}