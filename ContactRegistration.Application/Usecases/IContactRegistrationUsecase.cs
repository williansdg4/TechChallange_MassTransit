using TechChallange.Shared.Dtos.Output;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactRegistration.Application.Usecases
{
    public interface IContactRegistrationUsecase
    {
        Task Insert(InsertContactEventDto eventMessage);
        Task Update(UpdateContactEventDto eventMessage);
        Task Delete(DeleteContactEventDto eventMessage);
        List<ContactOutputDto> GetAll();
    }
}
