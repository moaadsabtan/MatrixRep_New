using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Defines IKafka Producer
    /// </summary>
    public interface IKafkaProducer
    {
        /// <summary>
        /// Produces a message to Kafka asynchronously.
        /// </summary>
        /// <param name="payload">Can be any object.</param>
        /// <returns>A <see cref="Task"/> Produce Async</returns>
        Task ProduceAsync(object payload);
    }
}
