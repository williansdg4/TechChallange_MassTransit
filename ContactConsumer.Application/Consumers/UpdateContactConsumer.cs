using TechChallangeSub.ContactConsumer.Application.Usecases;
using MassTransit;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactConsumer.Application.Consumers
{
    public class UpdateContactConsumer : IConsumer<UpdateContactEventDto>
    {
        private readonly IContactConsumerUsecase _usecase;

        public UpdateContactConsumer(IContactConsumerUsecase usecase)
        {
            _usecase = usecase;
        }

        public async Task Consume(ConsumeContext<UpdateContactEventDto> context)
        {
            await _usecase.Update(context.Message);
        }
    }
}
