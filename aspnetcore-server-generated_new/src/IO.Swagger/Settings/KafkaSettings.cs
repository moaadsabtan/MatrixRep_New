namespace IO.Swagger.Settings
{
    /// <summary>
    /// Configuration settings for connecting to a Kafka cluster.
    /// </summary>
    public class KafkaSettings
    {
        /// <summary>
        /// Gets or sets the Kafka bootstrap servers (comma-separated if multiple).
        /// Default is "localhost:9092".
        /// </summary>
        public string BootstrapServers { get; set; } = "localhost:9092";

        /// <summary>
        /// Gets or sets the Kafka topic to which messages will be produced.
        /// Default is "math-operations".
        /// </summary>
        public string Topic { get; set; } = "math-operations";
    }
}
