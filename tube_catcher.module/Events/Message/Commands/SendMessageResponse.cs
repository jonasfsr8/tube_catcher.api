namespace tube_catcher.module.Events.Message.Commands
{
    public class SendMessageResponse
    {
        public Guid CorrelationId { get; set; }
        public string MessageSent { get; set; }
        public DateTimeOffset DateSent { get; set; }
    }
}
