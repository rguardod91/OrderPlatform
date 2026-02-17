namespace OrderPlatform.Persistence.Outbox
{
    public class OutboxMessage
    {
        public Guid Id { get; private set; }
        public DateTime OccurredOn { get; private set; }
        public string Type { get; private set; }
        public string Payload { get; private set; }
        public DateTime? ProcessedOn { get; private set; }

        private OutboxMessage() { }

        public OutboxMessage(Guid id, DateTime occurredOn, string type, string payload)
        {
            Id = id;
            OccurredOn = occurredOn;
            Type = type;
            Payload = payload;
        }

        public void MarkAsProcessed()
        {
            ProcessedOn = DateTime.UtcNow;
        }
    }
}