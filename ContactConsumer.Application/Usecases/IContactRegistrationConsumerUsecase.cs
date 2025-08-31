using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactConsumer.Application.Usecases
{
    public interface IContactConsumerUsecase
    {
        Task Delete(DeleteContactEventDto id);
        Task Insert(InsertContactEventDto eventDto);
        Task Update(UpdateContactEventDto eventDto);
    }
}
