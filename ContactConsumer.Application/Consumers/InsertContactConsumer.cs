using TechChallangeSub.ContactConsumer.Application.Usecases;
using MassTransit;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactConsumer.Application.Consumers
{
    public class InsertContactConsumer : IConsumer<InsertContactEventDto>
    {
        private readonly IContactConsumerUsecase _usecase;

        public InsertContactConsumer(IContactConsumerUsecase usecase)
        {
            _usecase = usecase;
        }

        public async Task Consume(ConsumeContext<InsertContactEventDto> context)
        {
            Console.WriteLine($"[CONSUMER] Recebido ID={context.Message}");
            await _usecase.Insert(context.Message);
        }
    }
}
