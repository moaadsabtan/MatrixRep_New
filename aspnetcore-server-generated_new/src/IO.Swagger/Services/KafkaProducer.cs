using Confluent.Kafka;
using IO.Swagger.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Defines Kafka Producer
    /// </summary>
    public class KafkaProducer : IKafkaProducer, IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly KafkaSettings _settings;
        private readonly ILogger<KafkaProducer> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="KafkaProducer"/> class.
        /// Configures a Kafka producer using the provided settings and logger.
        /// </summary>
        /// <param name="options">The Kafka configuration options.</param>
        /// <param name="logger">The logger used for logging producer events and errors.</param>
        public KafkaProducer(IOptions<KafkaSettings> options, ILogger<KafkaProducer> logger)
        {
            _settings = options.Value;
            _logger = logger;

            var config = new ProducerConfig { BootstrapServers = _settings.BootstrapServers };
            _producer = new ProducerBuilder<string, string>(config).Build();
        }
        /// <summary>
        /// Produces a message to the configured Kafka topic asynchronously.
        /// </summary>
        /// <param name="payload">The message payload to send. Can be any object, which will be serialized to JSON.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task ProduceAsync(object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            var msg = new Message<string, string> { Key = Guid.NewGuid().ToString(), Value = json };
            try
            {
                var result = await _producer.ProduceAsync(_settings.Topic, msg);
                _logger.LogInformation("Produced Kafka event: {TopicPartitionOffset}", result.TopicPartitionOffset);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kafka publish failed");
            }
        }
        /// <summary>
        /// Disposes the Kafka producer and releases any unmanaged resources.
        /// </summary>
        public void Dispose() => _producer?.Dispose();
    }
}
