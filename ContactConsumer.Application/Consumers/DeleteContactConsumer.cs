using MassTransit;
using TechChallangeSub.ContactConsumer.Application.Usecases;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactConsumer.Application.Consumers
{
    public class DeleteContactConsumer : IConsumer<DeleteContactEventDto>
    {
        private readonly IContactConsumerUsecase _usecase;

        public DeleteContactConsumer(IContactConsumerUsecase usecase)
        {
            _usecase = usecase;
        }

        public async Task Consume(ConsumeContext<DeleteContactEventDto> context)
        {
            await _usecase.Delete(context.Message);
        }
    }
}
