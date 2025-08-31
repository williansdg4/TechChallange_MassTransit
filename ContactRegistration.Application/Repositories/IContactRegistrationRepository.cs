using TechChallange.Shared.Dtos.Output;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactRegistration.Application.Repositories
{
    public interface IContactRegistrationRepository
    {
        Task Delete(DeleteContactEventDto eventMessage);
        Task Insert(InsertContactEventDto eventMessage);
        Task Update(UpdateContactEventDto eventMessage);
        List<ContactOutputDto> GetAll();
    }
}
