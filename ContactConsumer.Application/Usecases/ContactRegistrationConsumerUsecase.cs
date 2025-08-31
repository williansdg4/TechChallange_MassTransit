using AutoMapper;
using TechChallangeSub.ContactConsumer.Application.Repositories;
using TechChallangeSub.Shared.Dtos.Event;
using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.ContactConsumer.Application.Usecases
{
    public class ContactConsumerUsecase(IContactConsumerRepository _repository, IMapper _mapper)
        : IContactConsumerUsecase
    {
        public async Task Delete(DeleteContactEventDto eventDto)
        {
            await _repository.DeleteContact(eventDto.Id);
        }

        public async Task Insert(InsertContactEventDto eventDto)
        {
            var entity = _mapper.Map<Contact>(eventDto);
            await _repository.CreateContact(entity);
        }

        public async Task Update(UpdateContactEventDto eventDto)
        {
            var entity = _mapper.Map<Contact>(eventDto);
            await _repository.UpdateContact(entity);
        }
    }
}
