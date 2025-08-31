namespace TechChallangeSub.ContactRegistration.Infrastructure.MessageBus
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T message, string queue, string routingKey) where T : class;
    }
}
