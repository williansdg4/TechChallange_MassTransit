using MassTransit;

namespace TechChallangeSub.ContactRegistration.Infrastructure.MessageBus
{
    public class EventPublisher: IEventPublisher
    {
        private readonly ISendEndpointProvider _sendEndpointProvider;

        public EventPublisher(ISendEndpointProvider sendEndpointProvider)
        {
            _sendEndpointProvider = sendEndpointProvider;
        }

        public async Task PublishAsync<T>(T message, string queue, string routingKey) where T : class
        {
            var endpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queue}"));
            await endpoint.Send(message, context =>
            {
                context.SetRoutingKey(routingKey);
            });            
        }
    }
}
