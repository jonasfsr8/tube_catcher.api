namespace tube_catcher.core.Interfaces.Messages
{
    public interface IMessagePublisher<T>
    {
        Task PublishAsync(T message);
    }
}
