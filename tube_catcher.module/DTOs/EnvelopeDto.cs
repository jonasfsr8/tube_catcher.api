namespace tube_catcher.module.DTOs
{
    public class EnvelopeDto
    {
        public string Type { get; private set; }
        public string Payload { get; private set; }
        public DateTimeOffset DateCreated { get; private set; }
        public string CorrelationId { get; private set; }
        public string Source { get; private set; }
        public int RetryCount { get; private set; }

        public EnvelopeDto(string type, string payload, string source)
        {
            Type = type;
            Payload = payload;
            Source = source;
            DateCreated = DateTime.UtcNow;
            CorrelationId = Guid.NewGuid().ToString();
            RetryCount = 0;
        }

        public void IncrementRetry()
        {
            RetryCount++;
        }
    }
}
