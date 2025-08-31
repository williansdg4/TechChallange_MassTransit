using TechChallange.Shared.Dtos.Output;
using TechChallangeSub.ContactRegistration.Application.Repositories;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactRegistration.Application.Usecases
{
    public class ContactRegistrationUsecase(IContactRegistrationRepository _repository) : IContactRegistrationUsecase
    {
        public async Task Delete(DeleteContactEventDto eventMessage) => await _repository.Delete(eventMessage);
        public async Task Insert(InsertContactEventDto eventMessage) => await _repository.Insert(eventMessage);
        public async Task Update(UpdateContactEventDto eventMessage) => await _repository.Update(eventMessage);
        public List<ContactOutputDto> GetAll() => _repository.GetAll();
    }
}
