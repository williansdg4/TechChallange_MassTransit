using AutoMapper;
using TechChallangeSub.ContactRegistration.Api.Dtos.Request;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactRegistration.Api.Mappers
{
    public class ContactProfile: Profile
    {
        public ContactProfile()
        {
            CreateMap<ContactRequestDto, ContactEventDto>();
            CreateMap<InsertContactRequestDto, InsertContactEventDto>();
            CreateMap<UpdateContactRequestDto, UpdateContactEventDto>();
            CreateMap<DeleteContactRequestDto, DeleteContactEventDto>();
        }
    }
}
